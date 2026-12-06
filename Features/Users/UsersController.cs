using Microsoft.AspNetCore.Mvc;
using ExpoCbtApi.Features.Users.DTOs;
using ExpoCbtApi.Shared.Responses;

namespace ExpoCbtApi.Features.Users;

/// <summary>
/// User management API endpoints
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    /// <summary>
    /// Initialize the Users controller
    /// </summary>
    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    /// <summary>
    /// Get all users
    /// </summary>
    /// <returns>List of all users</returns>
    /// <response code="200">Returns list of users</response>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<UserResponse>>), 200)]
    public async Task<ActionResult<ApiResponse<IEnumerable<UserResponse>>>> GetAll()
    {
        var users = await _userService.GetAllUsersAsync();
        return Ok(ApiResponse<IEnumerable<UserResponse>>.Ok(users, "Users retrieved successfully"));
    }

    /// <summary>
    /// Get a user by ID
    /// </summary>
    /// <param name="id">The user ID</param>
    /// <returns>User details</returns>
    /// <response code="200">Returns the user</response>
    /// <response code="404">User not found</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponse<UserResponse>), 200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<ApiResponse<UserResponse>>> GetById(int id)
    {
        var user = await _userService.GetUserByIdAsync(id);
        return Ok(ApiResponse<UserResponse>.Ok(user!, "User retrieved successfully"));
    }

    /// <summary>
    /// Create a new user
    /// </summary>
    /// <param name="createUserResponse">User data</param>
    /// <returns>Created user</returns>
    /// <response code="201">User created successfully</response>
    /// <response code="400">Invalid input data</response>
    /// <response code="409">Email already exists</response>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<UserResponse>), 201)]
    [ProducesResponseType(400)]
    [ProducesResponseType(409)]
    public async Task<ActionResult<ApiResponse<UserResponse>>> Create(CreateUserRequest createUserResponse)
    {
        var user = await _userService.CreateUserAsync(createUserResponse);
        return CreatedAtAction(nameof(GetById), new { id = user.Id },
            ApiResponse<UserResponse>.Ok(user, "User created successfully"));
    }

    /// <summary>
    /// Update an existing user
    /// </summary>
    /// <param name="id">The user ID</param>
    /// <param name="updateUserResponse">Updated user data</param>
    /// <returns>Updated user</returns>
    /// <response code="200">User updated successfully</response>
    /// <response code="404">User not found</response>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ApiResponse<UserResponse>), 200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<ApiResponse<UserResponse>>> Update(int id, UpdateUserRequest updateUserResponse)
    {
        var user = await _userService.UpdateUserAsync(id, updateUserResponse);
        return Ok(ApiResponse<UserResponse>.Ok(user!, "User updated successfully"));
    }

    /// <summary>
    /// Delete a user
    /// </summary>
    /// <param name="id">The user ID</param>
    /// <returns>Success message</returns>
    /// <response code="200">User deleted successfully</response>
    /// <response code="404">User not found</response>
    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(ApiResponse), 200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<ApiResponse>> Delete(int id)
    {
        await _userService.DeleteUserAsync(id);
        return Ok(ApiResponse.Ok("User deleted successfully"));
    }
}
