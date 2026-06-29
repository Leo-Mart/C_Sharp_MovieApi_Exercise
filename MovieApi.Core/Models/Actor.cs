using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MovieApi.Core.Models
{
    public class Actor
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id {get;set;}
        public string Name {get;set;} = string.Empty;
        public string BirthYear {get;set;} = string.Empty;
        public ICollection<MovieEntity> Movies {get;set;} = new List<MovieEntity>();
    }
}