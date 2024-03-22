


using Postgrest.Attributes;
using Postgrest.Models;

namespace GymTracker.Models
{

        [Table("exercises")]
        public class Exercise : BaseModel
        {
             [PrimaryKey("id", false)]
             public int Id { get; set; }


             [Column("name")]
             public string Name { get; set; }

             [Column("desc")]
             public string Desc { get; set; }

             [Column("sets")]
             public string Sets { get; set; }

             [Column("reps")]
             public string Reps { get; set; }

             [Column("created_at", ignoreOnInsert: true)]
             public DateTime CreatedAt { get; set; }


    }



    //public class User
    //{
    //    [PrimaryKey, AutoIncrement]
    //    public int Id { get; set; }
    //    public string Username { get; set; }
    //    public string Email { get; set; }
    //    public string Password { get; set; }
    //    public string PasswordHash { get; set; }



    //}






}
