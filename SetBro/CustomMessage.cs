namespace SetBro
{
    // Egyszerű figyelmeztető / hibaüzenet a ViewModelből a View felé (WeakReferenceMessenger)
    public class CustomMessage
    {
        public string Title { get; set; }
        public string Text { get; set; }
    }

    // Megerősítést kérő üzenet (pl. törlés előtt)
    public class ConfirmMessage
    {
        public string Title { get; set; }
        public string Text { get; set; }
        public Func<Task> OnConfirmAsync { get; set; }
    }
}
