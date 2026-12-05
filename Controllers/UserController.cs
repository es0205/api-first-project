using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WEB_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //fix: A controller class name ends with Controller. The route stays api/User.
    //fix: The file is renamed to UserController.cs, so it matches the class
    public class UserController : ControllerBase
    {
        // GET: api/<User>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<User>/5
        [HttpGet("{id}")]
        //The assignment asks all functions to use async/await: return Task<ActionResult<...>>
        //The assignment asks for no file access in the code: the data is in the database now, read it through a repository with the DbContext
        public ActionResult<Users> Get(int id)
        {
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
        //fix: The path never changes, so it can be readonly
        //The assignment asks for no trace of the old data file in the code: the data is read and saved through the DbContext
        static readonly string FilePath = "User.txt";
        // POST api/<User>
        [HttpPost]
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
        [HttpPost("Login")]

        public ActionResult<UserLog> PostLog([FromBody] UserLog loginUser)
        {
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
                        return Ok(loginUser);
                }
            }

            return NotFound();
        }

        // PUT api/<User>/5
        [HttpPut("{id}")]
        //The assignment asks PUT to return Ok(): change void to IActionResult and return Ok() at the end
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
        public void Delete(int id)
        {
        }
    }
}
