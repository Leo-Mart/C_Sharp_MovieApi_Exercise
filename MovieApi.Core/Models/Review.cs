using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MovieApi.Core.Models
{
    public class Review
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id {get;set;}
        public string ReviewerName {get;set;} = string.Empty;
        public string Comment {get;set;} = string.Empty;
        [Range(1, 5)]
        public int Rating {get;set;} 
        public Guid MovieId {get;set;}
    }
}