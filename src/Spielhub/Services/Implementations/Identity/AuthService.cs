using Spielhub.DTOs.Identity;
using Spielhub.Entities.Identity;
using Spielhub.Exceptions;
using Spielhub.Repositories.Interfaces;
using Spielhub.Security.Hashing;
using Spielhub.Security.Jwt;
using Spielhub.Services.Interfaces.Identity;

namespace Spielhub.Services.Implementations.Identity
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly ITokenRepository _tokenRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IJwtProvider _jwtProvider;
        public AuthService(IUserRepository userRepository, ITokenRepository tokenRepository, IPasswordHasher passwordHasher, IJwtProvider jwtProvider)
        {
            _userRepository = userRepository;
            _tokenRepository = tokenRepository;
            _passwordHasher = passwordHasher;
            _jwtProvider = jwtProvider;
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto requestDto)
        {
            if (await _userRepository.ExistsByUsernameOrEmailAsync(requestDto.Username, requestDto.Email))
            {
                throw new ConflictException("Username or Email already exists!");
            }
            var hash = _passwordHasher.HashPassword(requestDto.Password);
            var user = new User(requestDto.Email, requestDto.Username, hash, requestDto.DisplayName);

            await _userRepository.AddAsync(user);
            await _userRepository.SaveChangeAsync();

            return await GenerateAuthResponseAsync(user);
        }

        private async Task<AuthResponseDto> GenerateAuthResponseAsync(User user)
        {
            var accessToken = _jwtProvider.GenerateAccessToken(user);
            var refreshToken = _jwtProvider.GenerateRefreshToken();

            var tokenEntity = new Token(user.Id, refreshToken, DateTimeOffset.UtcNow);
            await _tokenRepository.AddAsync(tokenEntity);
            await _tokenRepository.SaveChangeAsync();

            return new AuthResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                User = new UserInforDto
                {
                    Id = user.Id,
                    DisplayName = user.DisplayName,
                    Username = user.Username,
                    Role = user.Role
                }
            };
        }

        public async Task<AuthResponseDto> LoginAsync(LoginRequestDto requestDto)
        {
            var user = await _userRepository.GetUserByUsernameOrEmailAsync(requestDto.UsernameOrEmail);
            if(user == null || !_passwordHasher.VerifyPassword(requestDto.Password, user.PasswordHash))
            {
                // change by specific exception soon
                throw new UnauthorizedException("Invalid credentials");
            }
            return await GenerateAuthResponseAsync(user);
        }

        public async Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenRequestDto requestDto)
        {
            var tokenEntity = await _tokenRepository.GetRefreshTokenAsync(requestDto.RefreshToken);
            if (tokenEntity == null)
            {
                throw new UnauthorizedException("Invalid refreshToken.");
            }
            // reuse detect
            // neu token da bi revoke truoc do ma van co tinh gui vao request nay, chung to dang bi hacker mang token nay de co tinh xin token moi
            if(tokenEntity.RevokedAt != null)
            {
                // Huy toan bo token cua User dang bi loi dung de day tat ca cac thiet bi ra ngoai 
                // (vi co case 1 user dang nhap nhieu thiet bi thi can cho dang nhap lai het)
                await _tokenRepository.RevokeAllTokensForUserAsync(tokenEntity.UserId);
                await _tokenRepository.SaveChangeAsync();
                throw new UnauthorizedException("Security alert: Token compomise detected. All session revoked.");
            }
            // neu ko bi revoke thi check co het han tu nhien hay ko
            if(!tokenEntity.IsActive()) throw new UnauthorizedException("Refresh token expired. Please login again.");
            // Neu vua ko bi revoke vua ko het han. -> user hop le F5
            tokenEntity.Revoke();
            _tokenRepository.Update(tokenEntity);

            // sinh cap AT, RT moi
            var user = await _userRepository.GetByIdAsync(tokenEntity.UserId);
            if(user == null) throw new NotFoundException("User not found.");
            return await GenerateAuthResponseAsync(user);
        }

        public async Task RevokeTokensAsync(string refreshToken)
        {
            var tokenEntity = await _tokenRepository.GetRefreshTokenAsync(refreshToken);
            if(tokenEntity != null && tokenEntity.RevokedAt == null)
            {
                tokenEntity.Revoke();
                _tokenRepository.Update(tokenEntity);
                await _tokenRepository.SaveChangeAsync();
            }
        }
    }
}

