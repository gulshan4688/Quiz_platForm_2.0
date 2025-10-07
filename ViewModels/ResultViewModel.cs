using Quiz_platfrom.Models;

namespace Quiz_platfrom.ViewModels {
    public class ResultViewModel {
        public QuizAttempt Attempt { get; set; }
        public List<Question> Questions { get; set; }
        
    }
}
