using Microsoft.Win32;
using System.Windows;
using System.Windows.Controls;

namespace DQM2IruRuka
{
	/// <summary>
	/// Interaction logic for MainWindow.xaml
	/// </summary>
	public partial class MainWindow : Window
	{
		public MainWindow()
		{
			InitializeComponent();
		}

		private void Window_PreviewDragOver(object sender, DragEventArgs e)
		{
			e.Handled = e.Data.GetDataPresent(DataFormats.FileDrop);
		}

		private void Window_Drop(object sender, DragEventArgs e)
		{
			String[] files = e.Data.GetData(DataFormats.FileDrop) as String[];
			if (files == null) return;

			ViewModel vm = DataContext as ViewModel;
			if (vm == null) return;

			vm.LoadFile(files[0]);
		}

		private void TextBoxItemFilter_TextChanged(object sender, TextChangedEventArgs e)
		{
			var vm = DataContext as ViewModel;
			if (vm == null) return;
			vm.FilterItem();
		}

		private void ButtonChoiceMonsterType_Click(object sender, RoutedEventArgs e)
		{
			var monster = (sender as Button)?.DataContext as Monster;
			if (monster == null) return;

			monster.Type = Choice(ChoiceWindow.eType.eType, monster.Type);
		}

		private void ButtonChoiceEggType_Click(object sender, RoutedEventArgs e)
		{
			var egg = (sender as Button)?.DataContext as Egg;
			if (egg == null) return;

			egg.Type = Choice(ChoiceWindow.eType.eType, egg.Type);
		}

		private void ButtonChoiceMonsterSkill_Click(object sender, RoutedEventArgs e)
		{
			var number = (sender as Button)?.DataContext as Number;
			if (number == null) return;

			number.Value = Choice(ChoiceWindow.eType.eSkill, number.Value);
		}

		private void ButtonChoiceWeaponID_Click(object sender, RoutedEventArgs e)
		{
			var weapon = (sender as Button)?.DataContext as Weapon;
			if (weapon == null) return;

			weapon.ID = Choice(ChoiceWindow.eType.eWeapon, weapon.ID);
		}

		private void ButtonChoiceWeaponOption1_Click(object sender, RoutedEventArgs e)
		{
			var weapon = (sender as Button)?.DataContext as Weapon;
			if (weapon == null) return;

			weapon.Option1 = Choice(ChoiceWindow.eType.eOption, weapon.Option1);
		}

		private void ButtonChoiceWeaponOption2_Click(object sender, RoutedEventArgs e)
		{
			var weapon = (sender as Button)?.DataContext as Weapon;
			if (weapon == null) return;

			weapon.Option2 = Choice(ChoiceWindow.eType.eOption, weapon.Option2);
		}

		private void ButtonChoiceWeaponOption3_Click(object sender, RoutedEventArgs e)
		{
			var weapon = (sender as Button)?.DataContext as Weapon;
			if (weapon == null) return;

			weapon.Option3 = Choice(ChoiceWindow.eType.eOption, weapon.Option3);
		}

		private uint Choice(ChoiceWindow.eType type, uint id)
		{
			var dlg = new ChoiceWindow();
			dlg.ID = id;
			dlg.Type = type;
			dlg.ShowDialog();
			return dlg.ID;
		}
	}
}