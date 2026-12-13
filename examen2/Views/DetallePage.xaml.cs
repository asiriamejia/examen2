namespace examen2.Views;

public partial class DetallePage : ContentPage, IQueryAttributable
{
    public DetallePage() => InitializeComponent();

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("usuario", out var u)) BindingContext = u;
    }
}