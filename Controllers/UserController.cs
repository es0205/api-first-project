using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WEB_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        // GET: api/<User>
        [HttpGet]
        //The assignment asks all functions to use async/await: return Task<IEnumerable<string>>
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<User>/5
        [HttpGet("{id}")]
        //The assignment asks controller actions to use DTOs (for example UserResponseDto), not the model Users
        //The assignment asks all functions to use async/await: return Task<ActionResult<...>>
        public ActionResult<Users> Get(int id)
        {
            //The assignment asks for no file access in the code: read the user through the DbContext
            using (StreamReader reader = System.IO.File.OpenText(FilePath))
            {
                string? currentUserInFile;
                while ((currentUserInFile = reader.ReadLine()) != null)
                {
                    Users user =
                    JsonSerializer.Deserialize<Users>(currentUserInFile);
                    if (user.id == id)
                        return Ok(user);
                }
            }
            return NoContent();
        }
        //The assignment asks for no trace of the old data file in the code: the data is saved through the DbContext
        static readonly string FilePath = "User.txt";
        // POST api/<User>
        [HttpPost]
        //Why does POST fail with a validation error on Orders? The user has no Orders when registering: check the model and the request body
        public ActionResult<Users> Post([FromBody] Users user)
        {
            //The assignment asks for no file access in the code: save the user through the DbContext, and make this method async
            int numberOfUsers = System.IO.File.ReadLines(FilePath).Count();
            user.id = numberOfUsers + 1;
            string userJson = JsonSerializer.Serialize(user);
            System.IO.File.AppendAllText(FilePath, userJson +
            Environment.NewLine);
            return CreatedAtAction(nameof(Get),new { id = user.id },user);
        }

        //The assignment asks a wrong login to return NoContent() (204)
        //Why does the route /Login give 404 here? Check the route the client calls and the route declared on this method
        [HttpPost("Login")]

        //The assignment asks controller actions to use DTOs (for example LoginRequestDto), not the model UserLog
        //The assignment asks all functions to use async/await: return Task<ActionResult<...>>
        public ActionResult<UserLog> PostLog([FromBody] UserLog loginUser)
        {
            //The assignment asks for no file access in the code: check the login through the DbContext
            using (StreamReader reader = System.IO.File.OpenText(FilePath))
            {
                string? currentUserInFile;
                while ((currentUserInFile = reader.ReadLine()) != null)
                {
                    UserLog user =
                    JsonSerializer.Deserialize<UserLog>(currentUserInFile);
                    if (user.userName == loginUser.userName && user.password == loginUser.password)
                        //This returns what the client sent. Read the line as Users and return the user from the file,
                        //so the client gets all the details (with the id)
                        //Why does this return what the client sent? Read the line as Users and return the user from the file, so the client gets the id
                        return Ok(loginUser);
                }
            }

            return NotFound();
        }

        // PUT api/<User>/5
        [HttpPut("{id}")]
        //The assignment asks PUT to return Ok(): change void to IActionResult and return Ok() at the end
        //Why isn't PUT async and returning Task? The assignment asks all functions to use async/await
        //The assignment asks all functions to use async/await: return Task<IActionResult>
        public void Put(int id, [FromBody] Users userToUpdate)
        {
            string textToReplace = string.Empty;
            using (StreamReader reader =
            System.IO.File.OpenText(FilePath))
            {
                string currentUserInFile;
                while ((currentUserInFile = reader.ReadLine()) != null)
                {
                    Users user =
                    JsonSerializer.Deserialize<Users>(currentUserInFile);
                    if (user.id == id)
                    {
                        textToReplace = currentUserInFile;
                        //fix: Found- break
                        break;
                    }
                }
            }
            if(textToReplace != string.Empty)
{
                //fix: Keep the id, otherwise the updated user is saved without it
                userToUpdate.id = id;
                string text = System.IO.File.ReadAllText(FilePath);
                text = text.Replace(textToReplace,
                JsonSerializer.Serialize(userToUpdate));
                System.IO.File.WriteAllText(FilePath, text);
            }
        }

        // DELETE api/<User>/5
        [HttpDelete("{id}")]
        //The assignment asks all functions to use async/await: return Task<IActionResult>
        public void Delete(int id)
        {
        }
    }
}
