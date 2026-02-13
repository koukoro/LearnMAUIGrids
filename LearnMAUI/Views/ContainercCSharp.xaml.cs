namespace LearnMAUI.Views;

public partial class ContainercCSharp : ContentPage
{
	public ContainercCSharp()
	{
        /*
		//InitializeComponent();
		Button btn1 = new Button();
		btn1.Background = Color.FromRgba(255, 0, 0, 0.5);
		btn1.Text = "Кнопка 1";
		btn1.TextColor = Color.FromRgb(255, 255, 255);

		Button btn2 = new Button
		{
			Background = Colors.MediumVioletRed,
			Text = "Кнопка",
			TextColor = Colors.Yellow,
		};
		Grid grid = new Grid()
		{
			RowDefinitions =
			{
				new RowDefinition{Height = new GridLength(1, GridUnitType.Star) },
				new RowDefinition{Height = new GridLength(2, GridUnitType.Star) },
				new RowDefinition(),
			},
			ColumnDefinitions =
			{
				new ColumnDefinition{},
				new ColumnDefinition{Width = new GridLength(2, GridUnitType.Star) },
				new ColumnDefinition{Width = new GridLength(1, GridUnitType.Star) },
			},
			// Children - добавление дочерних элементов
			// Children = { btn1 }
		};

        // grid.Add(Добавляемый элемент, Номер столбца, Номер строки);
        grid.Add(btn1, 1, 0);
        grid.Add(btn2, 2, 1);
		grid.Add(new Button { Background = Colors.Yellow, Text = "Кнопка", TextColor = Colors.MediumVioletRed}, 2, 2);


		Label label1 = new Label { Text = "Метка 1" };
		Label label2 = new Label { Text = "Метка 1" };
		Label label3 = new Label { Text = "Метка 1" };
		StackLayout stackLayout = new StackLayout()
		{
			Children = { label1, label2, label3 }
		};
		stackLayout.Spacing = 10;

		grid.Add(stackLayout, 0, 0);

		// Content - это содержимое страницы
		Content = grid;
		*/

        Grid grid = new Grid()
        {
            RowDefinitions =
            {
                new RowDefinition{Height = new GridLength(1, GridUnitType.Star) },
                new RowDefinition{Height = new GridLength(1, GridUnitType.Star) },
                new RowDefinition{Height = new GridLength(1, GridUnitType.Star) },
            },
            ColumnDefinitions =
            {
                new ColumnDefinition{Width = new GridLength(1, GridUnitType.Star) },
                new ColumnDefinition{Width = new GridLength(1, GridUnitType.Star) },
                new ColumnDefinition{Width = new GridLength(1, GridUnitType.Star) },
            },
        };

        grid.Add(new Button { Background = Colors.Yellow, TextColor = Colors.Black, Text = "Метка 1" }, 1, 1);
        grid.Add(new Button { Background = Colors.DarkGreen }, 0, 2);

        Grid grid2 = new Grid()
        {
            RowDefinitions =
            {
                new RowDefinition{Height = new GridLength(1, GridUnitType.Star) },
                new RowDefinition{Height = new GridLength(1, GridUnitType.Star) },
                new RowDefinition{Height = new GridLength(1, GridUnitType.Star) },
            },
            ColumnDefinitions =
            {
                new ColumnDefinition{Width = new GridLength(1, GridUnitType.Star) },
                new ColumnDefinition{Width = new GridLength(1, GridUnitType.Star) },
                new ColumnDefinition{Width = new GridLength(1, GridUnitType.Star) },
            },
        };

        grid2.Add(new Button { Background = Colors.Yellow, TextColor = Colors.Black, Text = "Кнопка 1" }, 1, 0);
        grid2.Add(new Button { Background = Colors.Yellow, TextColor = Colors.Black, Text = "Кнопка 2" }, 0, 1);
        grid2.Add(new Button { Background = Colors.Yellow, TextColor = Colors.Black, Text = "Кнопка 3" }, 2, 1);
        grid2.Add(new Button { Background = Colors.Yellow, TextColor = Colors.Black, Text = "Кнопка 4" }, 1, 2);

        Grid grid3 = new Grid()
        {
            RowDefinitions =
            {
                new RowDefinition{Height = new GridLength(1, GridUnitType.Star) },
                new RowDefinition{Height = new GridLength(1, GridUnitType.Star) },
            },
            ColumnDefinitions =
            {
                new ColumnDefinition{Width = new GridLength(1, GridUnitType.Star) },
                new ColumnDefinition{Width = new GridLength(1, GridUnitType.Star) },
            },
        };

        grid3.Add(new Button { Background = Colors.Blue, TextColor = Colors.Black, Text = "Метка 2" }, 1, 0);
        grid3.Add(new Button { Background = Colors.BlueViolet, TextColor = Colors.Black, Text = "Метка 3" }, 1, 1);
        grid3.Add(new Button { Background = Colors.Yellow, TextColor = Colors.Black, Text = "Кнопка 5" }, 0, 0);
        grid3.Add(new Button { Background = Colors.Brown, TextColor = Colors.Black, Text = "Кнопка 6" }, 0, 1);

        grid.Add(grid2, 0, 0);
        grid.Add(grid3, 2, 2);

        Label label1 = new Label { Text = "Метка 1" };
        Label label2 = new Label { Text = "Метка 1" };
        Label label3 = new Label { Text = "Метка 1" };
        StackLayout stackLayout = new StackLayout()
        {
            Children = { label1, label2, label3 }
        };
        stackLayout.Spacing = 10;

        grid.Add(stackLayout, 0, 2);

        Content = grid;
    }
}