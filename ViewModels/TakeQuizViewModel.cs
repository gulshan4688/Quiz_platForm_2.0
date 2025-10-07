using Quiz_platfrom.Models;

namespace Quiz_platfrom.ViewModels {
    public class TakeQuizViewModel {

        public int AttemptId { get; set; }
        public string Topic { get; set; }                // quiz title/topic
        public int DurationSeconds { get; set; }
        public DateTime StartUtc { get; set; }
        public int RemainingSeconds { get; set; } = 600; // default 10 minutes
        public List<Question> Questions { get; set; }
    }
}
