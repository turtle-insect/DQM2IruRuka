using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace DQM2IruRuka
{
	internal class ViewModel
	{
		public ICommand OpenFileCommand { get; init; }
		public ICommand ForceOpenFileCommand { get; init; }
		public ICommand SaveFileCommand { get; init; }
		public ICommand ImportFileCommand { get; init; }
		public ICommand ExportFileCommand { get; init; }

		public String ItemFilter { get; set; } = String.Empty;
		private List<Item> AllItems = new List<Item>();
		public Info Info { get; private set; } = Info.Instance();
		public General General { get; set; } = new();
		public ObservableCollection<Item> Items { get; private set; } = new ObservableCollection<Item>();
		public ObservableCollection<Egg> Eggs { get; private set; } = new ObservableCollection<Egg>();
		public ObservableCollection<Weapon> Weapons { get; private set; } = new ObservableCollection<Weapon>();
		public ObservableCollection<Monster> Monsters { get; private set; } = new ObservableCollection<Monster>();

		public ViewModel()
		{
			OpenFileCommand = new RelayCommand(OpenFile, _ => true);
			ForceOpenFileCommand = new RelayCommand(ForceOpenFile, _ => true);
			SaveFileCommand = new RelayCommand(SaveFile, _ => true);
			ImportFileCommand = new RelayCommand(ImportFile, _ => true);
			ExportFileCommand = new RelayCommand(ExportFile, _ => true);
		}

		public void LoadFile(String filename)
		{
			FileOpen(filename, false);
		}

		private void Initialize()
		{
			General.Refresh();

			AllItems.Clear();
			foreach (var itemInfo in Info.Instance().Item)
			{
				AllItems.Add(new Item(0x136 + (itemInfo.Value - 1) * 2, itemInfo.Value));
			}
			FilterItem();

			{
				Eggs.Clear();
				Egg egg = new Egg(0xCB0);
				if (egg.Type != 0)
				{
					Eggs.Add(egg);
				}
			}

			Weapons.Clear();
			for (uint index = 0; index < 100; index++)
			{
				Weapon weapon = new Weapon(0x40B4 + index * 12);
				if (weapon.ID == 0) continue;

				Weapons.Add(weapon);
			}

			Monsters.Clear();
			for (uint index = 0; index < 500; index++)
			{
				Monster monster = new Monster(0x4580 + index * 220);
				if (monster.Type == 0) continue;

				Monsters.Add(monster);
			}
		}

		private void OpenFile(Object? parameter)
		{
			var dlg = new OpenFileDialog();
			if (dlg.ShowDialog() == false) return;
			FileOpen(dlg.FileName, false);
		}

		private void ForceOpenFile(Object? parameter)
		{
			var dlg = new OpenFileDialog();
			if (dlg.ShowDialog() == false) return;
			FileOpen(dlg.FileName, true);
		}

		private void SaveFile(Object? parameter)
		{
			SaveData.Instance().Save();
		}

		private void ImportFile(Object? parameter)
		{
			var dlg = new OpenFileDialog();
			if (dlg.ShowDialog() == false) return;

			SaveData.Instance().Import(dlg.FileName);
			Initialize();
		}

		private void ExportFile(Object? parameter)
		{
			var dlg = new SaveFileDialog();
			if (dlg.ShowDialog() == false) return;

			SaveData.Instance().Export(dlg.FileName);
		}

		private void FileOpen(String filename, bool force)
		{
			if (SaveData.Instance().Open(filename, force) == false)
			{
				MessageBox.Show("CheckSum Error", "File Open", MessageBoxButton.OK, MessageBoxImage.Error);
				return;
			}

			Initialize();
		}

		public void FilterItem()
		{
			Items.Clear();
			foreach (var item in AllItems)
			{
				String name = Info.Instance().Search(Info.Instance().Item, item.ID)?.Name;
				if (name?.IndexOf(ItemFilter) != -1) Items.Add(item);
			}
		}
	}
}
