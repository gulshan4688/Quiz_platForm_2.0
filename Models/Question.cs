using System.ComponentModel.DataAnnotations;

namespace Quiz_platfrom.Models {
    public class Question {
        public int Id { get; set; }
        public string Ques {  get; set; }
        public string OptionA {  get; set; }
        public string OptionB { get; set; }
        public string? OptionC { get; set; } 
        public string? OptionD { get; set; }
        public string CorrectOption { get; set; }
        // new 
        [Required, MaxLength(64)]
        public string Topic { get; set; } = "General";



    }
}
