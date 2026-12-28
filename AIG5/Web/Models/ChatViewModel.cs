namespace Web.Models
{
    public class ChatViewModel
    {
        public List<ConversationViewModel> Conversations { get; set; } = new List<ConversationViewModel>();
    }

    public class ConversationViewModel
    {
        public int Id { get; set; }
        public string Titre { get; set; } = string.Empty;
    }

}
