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
		public ICommand CopyMonsterCommand { get; init; }

		public String ItemFilter
		{
			get;
			set
			{
				field = value;
				FilterItem();
			}
		} = String.Empty;
		private List<Item> AllItems = new();
		public Info Info { get; init; } = Info.Instance();
		public General General { get; init; } = new();
		public ObservableCollection<Item> Items { get; init; } = new();
		public ObservableCollection<Egg> Eggs { get; init; } = new();
		public ObservableCollection<Weapon> Weapons { get; init; } = new();
		private uint maxMonsterIndex = 0;
		public int SelectMonsterIndex { get; set; } = -1;
		public ObservableCollection<Monster> Monsters { get; init; } = new();

		public ViewModel()
		{
			OpenFileCommand = new RelayCommand(OpenFile, _ => true);
			ForceOpenFileCommand = new RelayCommand(ForceOpenFile, _ => true);
			SaveFileCommand = new RelayCommand(SaveFile, _ => true);
			ImportFileCommand = new RelayCommand(ImportFile, _ => true);
			ExportFileCommand = new RelayCommand(ExportFile, _ => true);
			CopyMonsterCommand = new RelayCommand(CopyMonster, _ => true);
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
			ItemFilter = String.Empty;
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
			SelectMonsterIndex = -1;
			for (uint index = 0; index < 500; index++)
			{
				Monster monster = new Monster(0x4580 + index * 220);
				if (monster.Type == 0) continue;

				if (monster.Index > maxMonsterIndex) maxMonsterIndex = monster.Index;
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

		private void FilterItem()
		{
			Items.Clear();
			foreach (var item in AllItems)
			{
				String name = Info.Instance().Search(Info.Instance().Item, item.ID)?.Name;
				if (name?.IndexOf(ItemFilter) != -1) Items.Add(item);
			}
		}

		private void CopyMonster(Object? parameter)
		{
			if (SelectMonsterIndex < 0) return;
			if (SelectMonsterIndex >= Monsters.Count) return;
			if (Monsters.Count >= 500) return;

			uint address = 0x4580 + (uint)Monsters.Count * 220;
			SaveData.Instance().Copy(0x4580 + (uint)SelectMonsterIndex * 220, address, 220);
			Monster monster = new Monster(address);
			monster.Index = ++maxMonsterIndex;
			Monsters.Add(monster);

			// Total Count
			SaveData.Instance().WriteNumber(0xDC, 4, (uint)Monsters.Count);
		}
	}
}
