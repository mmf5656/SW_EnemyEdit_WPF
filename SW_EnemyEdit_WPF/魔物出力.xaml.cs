using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace SW_EnemyEdit_WPF
{
	/// <summary>
	/// 魔物出力.xaml の相互作用ロジック
	/// </summary>
	public partial class 魔物出力 : Window
	{
		public 魔物出力ViewModel ViewModel { get; set; }
		public List<魔物> 全魔物 { get; set; }
		public 魔物出力()
		{
			InitializeComponent();
			this.ViewModel = new 魔物出力ViewModel();
			this.DataContext = this.ViewModel;
		}
		private void Window_Loaded( object sender, RoutedEventArgs e )
		{
			using( var context = new DatabaseEntities() )
			{
				var data = context.魔物
					?.OrderBy(x => x.LV)
					?.ToList();
				全魔物 = data ?? new List<魔物>();
				//魔物部位の読み込み
				foreach( var v in this.全魔物 )
				{
					v.魔物部位
						.OrderBy( x => x.No )
						.ToList();
				}
				Search();
			}
		}
		private void Search()
		{
			IEnumerable<魔物> temp = this.全魔物;

			if( checkBoxSW25.IsChecked.Value )
			{
				temp = temp.Where( x => x.SW25 == true );
			}
			if( checkBoxSW20.IsChecked.Value )
			{
				temp = temp.Where( x => x.SW20 == true );
			}
			if( !string.IsNullOrWhiteSpace( TextBox検索名前.Text ) )
			{
				temp = temp.Where( x => x.名称.Contains( TextBox検索名前.Text ) );
			}
			if( !string.IsNullOrWhiteSpace( TextBox検索分類.Text ) )
			{
				temp = temp.Where( x => x.分類.Contains( TextBox検索分類.Text ) );
			}
			if( !string.IsNullOrWhiteSpace( TextBox検索タグ.Text ) )
			{
				temp = temp.Where( x => x.タグ.Contains( TextBox検索タグ.Text ) );
			}
			int num;
			if( !string.IsNullOrWhiteSpace( TextBox検索レベル最小.Text )
				&& int.TryParse( TextBox検索レベル最小.Text, out num ) )
			{
				temp = temp.Where( x => x.LV >= num );
			}
			if( !string.IsNullOrWhiteSpace( TextBox検索レベル最大.Text )
				&& int.TryParse( TextBox検索レベル最大.Text, out num ) )
			{
				temp = temp.Where( x => x.LV <= num );
			}

			this.ViewModel.全魔物 = new ObservableCollection<魔物>( temp.ToList() );
		}

		private void Button_ClickAdd( object sender, RoutedEventArgs e )
		{
			if( DataGrid全魔物.SelectedItem == null )
			{
				return;
			}
			var data = DataGrid全魔物.SelectedItem as 魔物;
			var clone = data.Clone();
			ViewModel.ピックアップ魔物.Add( clone );
		}
		private void Button_ClickRemove( object sender, RoutedEventArgs e )
		{
			if( DataGridピックアップ魔物.SelectedItem == null )
			{
				return;
			}
			var data = DataGridピックアップ魔物.SelectedItem as 魔物;
			ViewModel.ピックアップ魔物.Remove( data );
		}

		private void Button検索_Click( object sender, RoutedEventArgs e )
		{
			Search();
		}

		private void TextBoxOutput_GotFocus( object sender, RoutedEventArgs e )
		{
			var box = sender as TextBox;
			box.SelectAll();
		}

		private void ButtonOutput_Click( object sender, RoutedEventArgs e )
		{
			出力分類 分類 = (出力分類)ComboBoxOutput.SelectedItem;
			TextBoxOutput.Text = MonsterTextCreator.Create( this.ViewModel.ピックアップ魔物, 分類, checkBoxOutputSW25.IsChecked.Value );
		}

		private void DataGrid全魔物_KeyDown( object sender, KeyEventArgs e )
		{
			if( DataGrid全魔物.SelectedItem == null )
			{
				return;
			}
			魔物 m = DataGrid全魔物.SelectedItem as 魔物;
			switch( e.Key )
			{
			case Key.F1:
				{
					var window = new 魔物編集Window(m.Id, true);
					window.ShowDialog();
				}
				break;
			case Key.F2:
				{
					string str = MonsterTextCreator.Create(m, 出力分類.圧縮, true);
					Clipboard.SetText( str );
				}
				break;
			case Key.Space:
				{
					Button_ClickAdd( null, null );
				}
				break;
			}
		}

		private void DataGridピックアップ魔物_KeyDown( object sender, KeyEventArgs e )
		{
			if( !(DataGridピックアップ魔物.SelectedItem is 魔物 m) )
			{
				return;
			}
			switch( e.Key )
			{
			case Key.F1:
				{
					魔物 clone = m.Clone();
					var window = new 魔物編集Window(clone);
					window.ShowDialog();
					if( window.IsOK )
					{
						foreach( var v in clone.魔物部位 )
						{
							var target = m.魔物部位.Single(x => x.Id == v.Id);
							target.剣のかけら個数 = v.剣のかけら個数;
							target.瞬間打撃点 = v.瞬間打撃点;
							target.瞬間打撃点回数 = v.瞬間打撃点回数;
							target.瞬間防護点 = v.瞬間防護点;
							target.瞬間達成値 = v.瞬間達成値;
							target.追加攻撃 = v.追加攻撃;
							target.呪いの波動 = v.呪いの波動;
							target.世界の汚染 = v.世界の汚染;
						}
						int sum = clone.魔物部位.Sum(x => x.剣のかけら個数);
						if( sum > 0 )
						{
							m.剣のかけら個数 = sum;
							m.剣のかけら振分 = 剣のかけら振分分類.任意;
						}
					}
					this.ViewModel.ピックアップ魔物 = new ObservableCollection<魔物>( this.ViewModel.ピックアップ魔物 );
				}
				break;
			case Key.F2:
				{
					出力分類 分類 = (出力分類)ComboBoxOutput.SelectedItem;
					string str = MonsterTextCreator.Create(m, 分類, checkBoxOutputSW25.IsChecked.Value);
					Clipboard.SetText( str );
				}
				break;
			}
		}

		private void Window_KeyDown( object sender, KeyEventArgs e )
		{
		}
	}
}
