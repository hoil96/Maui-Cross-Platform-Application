using Assessement2.viewModel;
namespace Assessement2.views;

public partial class ReportsPg : ContentPage
{
	public ReportsPg(ReportsVm vm)
	{
		InitializeComponent();
        BindingContext = vm;
    }
}