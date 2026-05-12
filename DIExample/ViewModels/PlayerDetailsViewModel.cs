using DIExample.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Input;

namespace DIExample.ViewModels
{
	//[QueryProperty(nameof(PlayerName),"name")]
	//[QueryProperty(nameof(Player),"player")]
	public class PlayerDetailsViewModel : ViewModelBase,IQueryAttributable
	{
		private string? playerName;
		private PlayerScore? _player;
		
		public ICommand TakePhotoCommand{get;private set;}
		public ICommand PickPhotoCommand{get;private set;}

		// המאפיין שיחזיק את נתוני השחקן שיוצגו במסך
		public PlayerScore? Player
		{
			get => _player;
			set
			{
				if (_player != value)
				{
					_player = value;
					OnPropertyChanged();
				}
			}
		}

		public string? PlayerName
		{
			get => playerName;
			set
			{
				playerName = value;
				OnPropertyChanged();
			}
		}

		public DateTime currentDate { get; set; } = DateTime.Today;
		public PlayerDetailsViewModel()
		{
			// הבנאי כרגע ריק, הנתונים יגיעו דרך הניווט

			PickPhotoCommand = new Command(async () => { await PickPhotoAsync(); });
			TakePhotoCommand = new Command(async () => { await TakePhotoAsync(); });
		}

		private async Task TakePhotoAsync()
		{
			if (MediaPicker.Default.IsCaptureSupported)
			{
				FileResult photo = await MediaPicker.Default.CapturePhotoAsync();

				if (photo != null)
				{
					// save the file into local storage
					string localFilePath = Path.Combine(FileSystem.CacheDirectory, photo.FileName);

					using Stream sourceStream = await photo.OpenReadAsync();
					using FileStream localFileStream = File.OpenWrite(localFilePath);

					await sourceStream.CopyToAsync(localFileStream);
					Player.ProfileImage = localFilePath;
				}
			}
		}

		private async Task PickPhotoAsync()
		{
			throw new NotImplementedException();
		}

		public void ApplyQueryAttributes(IDictionary<string?, object> query)
		{
			Player = query["player"] as PlayerScore;
			//אם יש תווים מיוחדים או עברית לא ניתן להמיר ישירות (פרמטר פרימיטיבי)
			//PlayerName = query["name"].ToString();
			//צריך לבצע המרה
			PlayerName = HttpUtility.UrlDecode(query["name"].ToString());
		}
		private async Task RetrunToHomeAsync()
		{
			await Shell.Current.GoToAsync("//ScorePage/PlayerDetails/fff");

		}
	}
}
