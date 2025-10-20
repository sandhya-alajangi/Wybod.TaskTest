using Microsoft.AspNetCore.Mvc;
using Wybod.TaskTest.Data.Models;
using Wybod.TaskTest.Data.Repositories;

namespace Wybod.TaskTest.Controllers
{
    /// <summary>
    /// Controller for managing Tasks via CRUD endpoints.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly ITaskRepository _repository;
        private readonly ILogger<TasksController> _logger;

        public TasksController(ITaskRepository repository, ILogger<TasksController> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        /// <summary>
        /// Returns all tasks.
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<TaskItem>>> GetTasks()
        {
            try
            {
                _logger.LogInformation("Fetching all tasks");
                var tasks = _repository.GetAll();
                return Ok(tasks);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching tasks");
                return StatusCode(500, "An unexpected error occurred.");
            }
        }

        /// <summary>
        /// Retrieves a specific task by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the task to retrieve.</param>
        /// <returns>
        /// Returns <see cref="TaskItem"/> when a matching task is found.
        /// If no task exists with the specified ID, a <c>404 Not Found</c> result is returned.
        /// In case of an unexpected error, a <c>500 Internal Server Error</c> result is produced.
        /// </returns>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<TaskItem>> GetTask(Guid id)
        {
            try
            {
                _logger.LogInformation("Fetching task with ID: {TaskId}", id);
                var task = _repository.GetById(id);
                if (task == null)
                {
                    return NotFound($"Task with ID '{id}' not found.");
                }
                return Ok(task);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching task with ID: {TaskId}", id);
                return StatusCode(500, "An unexpected error occurred.");
            }
        }

        /// <summary>
        /// Creates a new task.
        /// </summary>
        /// <param name="task">The task details to create.</param>
        /// <returns>
        /// Returns the created <see cref="TaskItem"/> along with a <c>201 Created</c> status.
        /// If validation fails, a <c>400 Bad Request</c> result is returned.
        /// If an unexpected error occurs, a <c>500 Internal Server Error</c> is returned.
        /// </returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<TaskItem>> CreateTask([FromBody] TaskItem task)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(task.Title))
                    return BadRequest("Title is required.");

                _logger.LogInformation("Creating a new task: {Title}", task.Title);
                var created = _repository.Create(task);

                return CreatedAtAction(nameof(GetTask), new { id = created.Id }, created);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating task");
                return StatusCode(500, "An unexpected error occurred.");
            }
        }

        /// <summary>
        /// Updates an existing task by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the task to update.</param>
        /// <param name="task">The updated task details.</param>
        /// <returns>
        /// Returns <c>204 No Content</c> if the update was successful.
        /// If no matching record exists, a <c>404 Not Found</c> is returned.
        /// If an unexpected error occurs, a <c>500 Internal Server Error</c> is returned.
        /// </returns>
        [HttpPut("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateTask(Guid id, [FromBody] TaskItem task)
        {
            try
            {
                _logger.LogInformation("Updating task with ID: {TaskId}", id);
                var success = _repository.Update(id, task);
                if (!success)
                    return NotFound($"Task with ID '{id}' not found.");
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating task with ID: {TaskId}", id);
                return StatusCode(500, "An unexpected error occurred.");
            }
        }

        /// <summary>
        /// Deletes a specific task by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the task to delete.</param>
        /// <returns>
        /// Returns <c>204 No Content</c> if the deletion was successful.
        /// If no matching record is found, a <c>404 Not Found</c> is returned.
        /// If an unexpected error occurs, a <c>500 Internal Server Error</c> is returned.
        /// </returns>
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteTask(Guid id)
        {
            try
            {
                _logger.LogInformation("Deleting task with ID: {TaskId}", id);
                var success = _repository.Delete(id);
                if (!success)
                    return NotFound($"Task with ID '{id}' not found.");
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting task with ID: {TaskId}", id);
                return StatusCode(500, "An unexpected error occurred.");
            }
        }
    }
}
