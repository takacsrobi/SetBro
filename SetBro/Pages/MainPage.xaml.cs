using CommunityToolkit.Mvvm.Messaging;

namespace SetBro
{
    public partial class MainPage : ContentPage
    {
        MainPageViewModel VM;

        public MainPage(MainPageViewModel VM)
        {
            InitializeComponent();
            this.VM = VM;
            BindingContext = VM;

            WeakReferenceMessenger.Default.Register<CustomMessage>(this, async (r, m) =>
            {
                await Shell.Current.DisplayAlert(m.Title, m.Text, "OK");
            });

            WeakReferenceMessenger.Default.Register<ConfirmMessage>(this, async (r, m) =>
            {
                bool ok = await Shell.Current.DisplayAlert(m.Title, m.Text, "Igen", "Mégse");
                if (ok && m.OnConfirmAsync != null)
                {
                    await m.OnConfirmAsync();
                }
            });
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await VM.LoadAsync();
        }
    }
}
