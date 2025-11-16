namespace pediatrics_clinic_services.Services
{
    using Microsoft.Extensions.Logging;
    using MongoDB.Driver;
    using pediatrics_clinic_contracts.Enumerations;
    using pediatrics_clinic_contracts.Models;
    using pediatrics_clinic_contracts.Models.Request;
    using pediatrics_clinic_contracts.Models.Response;
    using pediatrics_clinic_persistence.Entities;
    using pediatrics_clinic_persistence.Extension;
    using pediatrics_clinic_persistence.Repository.User;
    using pediatrics_clinic_services.Interfaces;

    public class UserService(ILogger<UserService> logger, IJwtService jwtService, IUserRepository _userRepository) : IUserService
    {
        public async Task<Result<NewRegisterUserResponse>> CreateNewUserAsync(RegisterRequestDto registerRequestDto)
        {
            try
            {
                Result<bool> validationResult = registerRequestDto.Validate();
                if (validationResult.IsFailure)
                {
                    return Result.BadRequest<NewRegisterUserResponse>(validationResult.ErrorMessage);
                }

                // Check if user already exists by email
                bool userExists = await _userRepository.IsUserExistsByEmailIdAsync(registerRequestDto.Email);

                if (userExists)
                {
                    return Result.Failed<NewRegisterUserResponse>("User with this email already exists.");
                }

                string newUserId = Guid.NewGuid().ToString();
                string Token = jwtService.GenerateJwtToken(newUserId, registerRequestDto.Role);
                User newUser = await _userRepository.InsertAsync(new User
                {
                    Id = newUserId,
                    Email = registerRequestDto.Email,
                    Username = registerRequestDto.Username,
                    Password = registerRequestDto.Password, // Note: Password should be hashed in a real application
                    Role = RoleEnumeration.GetByName<RoleEnumeration>(registerRequestDto.Role).ToString(), // Convert RoleEnumeration to string
                    Tokens = new List<AuthToken>()
                    {
                        new AuthToken
                        {
                            Token = Token,
                        }
                    }
                });

                return Result.Success<NewRegisterUserResponse>(new NewRegisterUserResponse
                {
                    Message = "User registered successfully",
                    Token = Token, // Replace with actual token generation logic
                    User = new UserResponse
                    {
                        Id = newUser.Id!,
                        UserName = newUser.Username,
                        Email = newUser.Email,
                        Role = newUser.Role.ToString()
                    }
                });
            }
            catch (System.Exception ex)
            {
                logger.LogError(ex, "An error occurred while creating a new user.");
                return Result.Failed<NewRegisterUserResponse>("An error occurred while creating the user.");
            }
        }

        public async Task<Result<BaseReponse>> DeleteUser(string id)
        {
            try
            {
                bool isDeleted = await _userRepository.DeleteAsync(id);
                if (!isDeleted)
                {
                    return Result.NotFound<BaseReponse>("User not found.");
                }
                return Result.Success(new BaseReponse { Message = "User deleted successfully" });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while deleting the user.");
                return Result.Failed<BaseReponse>("An error occurred while deleting the user.");
            }
        }

        public async Task<Result<List<AvailabilityDto>>> GetAvailabilityById(string id)
        {
            try
            {
                var user = await _userRepository.GetByIdAsync(id);
                if (user == null)
                {
                    return Result.NotFound<List<AvailabilityDto>>("User not found.");
                }

                if (user.Availability == null)
                {
                    return Result.NotFound<List<AvailabilityDto>>("Availability not found for user.");
                }

                return Result.Success(user.Availability.Select(x => new AvailabilityDto
                {
                    Date = x.Date,
                    Slots = x.Slots
                }).ToList());
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error retrieving availability by user ID");
                return Result.Failed<List<AvailabilityDto>>("Error retrieving user by ID.");
            }
        }

        public async Task<Result<List<ProviderResponse>>> GetProviders()
        {
            try
            {
                List<User> users = await _userRepository.GetAllByRoleAsync(RoleEnumeration.Provider.ToString());
                List<ProviderResponse> providers = users.Select(user => new ProviderResponse
                {
                    Id = user.Id!,
                    Email = user.Email,
                    Specialty = user.Specialty ?? "General Practice",
                    FirstName = user.FirstName ?? "Unknown",
                    LastName = user.LastName ?? "Provider"
                }).ToList();

                return Result.Success<List<ProviderResponse>>(providers);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while retrieving providers.");
                return Result.Failed<List<ProviderResponse>>("An error occurred while retrieving providers.");
            }
        }

        public async Task<Result<UserResponse>> GetUserById(string userId)
        {
            try
            {
                User? user = await _userRepository.GetByIdAsync(userId);

                if (user == null)
                {
                    logger.LogInformation($"User with ID {userId} not found.");
                    return Result.NotFound<UserResponse>("User not found.");
                }

                return Result.Success(new UserResponse
                {
                    Id = user.Id!,
                    UserName = user.Username,
                    Email = user.Email,
                    Role = user.Role.ToString()
                });
            }
            catch (System.Exception)
            {
                logger.LogError($"An error occurred while retrieving user with ID {userId}.");
                return Result.Failed<UserResponse>("An error occurred while retrieving the user.");
            }
        }

        public async Task<Result<UserResponse>> GetUserByIdAndTokenAsync(string userId, string jwtToken)
        {
            try
            {
                User? user = await _userRepository.GetUserByIdAndTokenAsync(userId, jwtToken);

                if (user == null)
                {
                    logger.LogInformation($"User with ID {userId} not found.");
                    return Result.NotFound<UserResponse>("User not found.");
                }

                return Result.Success(new UserResponse
                {
                    Id = user.Id!,
                    UserName = user.Username,
                    Email = user.Email,
                    Role = user.Role.ToString()
                });
            }
            catch (System.Exception)
            {
                logger.LogError($"An error occurred while retrieving user with ID {userId}.");
                return Result.Failed<UserResponse>("An error occurred while retrieving the user.");
            }
        }

        public async Task<Result<UserProfile>> GetUserProfileById(string userId)
        {
            try
            {
                User? user = await _userRepository.GetByIdAsync(userId);

                if (user == null)
                {
                    logger.LogInformation($"User with ID {userId} not found.");
                    return Result.NotFound<UserProfile>("User not found.");
                }

                return Result.Success(new UserProfile
                {
                    FirstName = user.FirstName ?? string.Empty,
                    LastName = user.LastName ?? string.Empty,
                    Specialty = user.Specialty,
                    Id = user.Id!,
                    UserName = user.Username,
                    Email = user.Email,
                    Role = user.Role.ToString()
                });
            }
            catch (System.Exception)
            {
                logger.LogError($"An error occurred while retrieving user with ID {userId}.");
                return Result.Failed<UserProfile>("An error occurred while retrieving the user.");
            }
        }

        public async Task<Result<List<ProviderResponse>>> GetUsers()
        {
            try
            {
                List<User> users = (await _userRepository.GetAllAsync()).ToList();
                List<ProviderResponse> providers = users.Select(user => new ProviderResponse
                {
                    Id = user.Id!,
                    Email = user.Email,
                    Specialty = user.Specialty ?? "General Practice",
                    FirstName = user.FirstName ?? "Unknown",
                    LastName = user.LastName ?? "Provider"
                }).ToList();

                return Result.Success<List<ProviderResponse>>(providers);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while retrieving providers.");
                return Result.Failed<List<ProviderResponse>>("An error occurred while retrieving providers.");
            }
        }

        public async Task<Result<NewRegisterUserResponse>> LoginUserAsync(LoginRequestDto requestDto)
        {
            try
            {
                Result<bool> validationResult = requestDto.Validate();
                if (validationResult.IsFailure)
                {
                    return Result.BadRequest<NewRegisterUserResponse>(validationResult.ErrorMessage);
                }

                // Check if user already exists by email
                User? user = await _userRepository.GetUserByEmailIdAsync(requestDto.Email);

                if (user == null)
                {
                    logger.LogInformation($"Login failed: User with email ${requestDto.Email} not found.");
                    return Result.NotFound<NewRegisterUserResponse>("User with this email already exists.");
                }

                // Check if the password matches
                if (!user.MatchPassword(requestDto.Password))
                {
                    logger.LogInformation($"Password mismatch for user with email {requestDto.Email}.");
                    return Result.BadRequest<NewRegisterUserResponse>("Invalid email or password.");
                }

                string Token = jwtService.GenerateJwtToken(user.Id!, user.Role);

                // Update user's tokens
                user.Tokens.Add(new AuthToken { Token = Token });
                await _userRepository.UpdateAsync(user);

                return Result.Success<NewRegisterUserResponse>(new NewRegisterUserResponse
                {
                    Message = "User loged in successfully",
                    Token = Token, // Replace with actual token generation logic
                    User = new UserResponse
                    {
                        Id = user.Id!,
                        UserName = user.Username,
                        Email = user.Email,
                        Role = user.Role.ToString()
                    }
                });
            }
            catch (System.Exception ex)
            {
                logger.LogError(ex, "An error occurred while logging in the user.");
                return Result.Failed<NewRegisterUserResponse>("An error occurred while login.");
            }
        }

        public async Task<Result<AvailabilityRequest>> SetAvailability(AvailabilityRequest availability)
        {
            try
            {
                var update = Builders<User>.Update.Set("Availability", availability.Availability);

                var options = new FindOneAndUpdateOptions<User>
                {
                    ReturnDocument = ReturnDocument.After // return updated document
                };
                User? user = await _userRepository.FindOneAndUpdateAsync(p => p.Id == availability.UserId, update, options);
                if (user == null)
                {
                    logger.LogInformation($"User with ID {availability.UserId} not found.");
                    return Result.NotFound<AvailabilityRequest>("User not found.");
                }

                return Result.Success(new AvailabilityRequest
                {
                    Availability = availability.Availability,
                    UserId = user.Id!
                });
            }
            catch (System.Exception)
            {
                logger.LogError($"An error occurred while setting availability for user with ID {availability.UserId}.");
                return Result.Failed<AvailabilityRequest>("An error occurred while setting availability.");
            }
        }

        public async Task<Result<UserProfile>> UpdateUserProfileAsync(UserUpdateRequestDto requestDto)
        {
            try
            {
                var updateDef = Builders<User>.Update
                    .Set(u => u.FirstName, requestDto.FirstName)
                    .Set(u => u.LastName, requestDto.LastName)
                    .Set(u => u.Email, requestDto.Email);

                if (!string.IsNullOrEmpty(requestDto.Specialty))
                {
                    updateDef = updateDef.Set(u => u.Specialty, requestDto.Specialty);
                }

                var options = new FindOneAndUpdateOptions<User>
                {
                    ReturnDocument = ReturnDocument.After,
                    Projection = Builders<User>.Projection.Exclude(u => u.Password).Exclude(u => u.Tokens)
                };

                User? user = await _userRepository.FindOneAndUpdateAsync(
                    u => u.Email == requestDto.Email,
                    updateDef,
                    options
                );

                if (user == null)
                {
                    logger.LogInformation($"User with email {requestDto.Email} not found.");
                    return Result.NotFound<UserProfile>("User not found.");
                }

                return Result.Success(new UserProfile
                {
                    FirstName = user.FirstName ?? string.Empty,
                    LastName = user.LastName ?? string.Empty,
                    Specialty = user.Specialty,
                    Id = user.Id!,
                    UserName = user.Username,
                    Email = user.Email,
                    Role = user.Role.ToString()
                });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error updating profile");
                return Result.Failed<UserProfile>("An error occurred while updating the profile.");
            }
        }
    }
}