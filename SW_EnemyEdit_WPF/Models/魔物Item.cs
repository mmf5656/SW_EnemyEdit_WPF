using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SW_EnemyEdit_WPF.Models
{
	[Table("魔物")]
	public class 魔物Item
	{
		[Key]
		[Required]
		public int Id { set; get; }
		[Required]
		public string 分類 { set; get; }
		[Required]
		public int LV { set; get; }
		[Required]
		public string 名前 { set; get; }
		[Required]
		public string 名称 { set; get; }
		[Required]
		public string 知能 { set; get; }
		[Required]
		public string 知覚 { set; get; }
		[Required]
		public string 反応 { set; get; }
		[Required]
		public string 言語 { set; get; }
		[Required]
		public string 生息地 { set; get; }
		[Required]
		public int 知名度 { set; get; }
		[Required]
		public int 弱点値 { set; get; }
		[Required]
		public string 弱点 { set; get; }
		[Required]
		public int 先制値 { set; get; }
		[Required]
		public string 移動速度 { set; get; }
		[Required]
		public int 生命抵抗力 { set; get; }
		[Required]
		public int 精神抵抗力 { set; get; }

		[Required]
		public int 穢れ点 { set; get; }
		[Required]
		public int 部位数 { set; get; }
		[Required]
		public string 部位数内訳 { set; get; }
		[Required]
		public string コア部位 { set; get; }
		[Required]
		public string 特殊能力 { set; get; }
		[Required]
		public string 戦利品 { set; get; }
		[Required]
		public string 解説 { set; get; }

		public 魔物Item()
		{
			Id			= 0;
			分類		= string.Empty;
			LV			= 0;
			名前		= string.Empty;
			名称		= string.Empty;
			知能		= string.Empty;
			知覚		= string.Empty;
			反応		= string.Empty;
			言語		= string.Empty;
			生息地		= string.Empty;
			知名度		= 0;
			弱点値		= 0;
			弱点		= string.Empty;
			先制値		= 0;
			移動速度	= string.Empty;
			生命抵抗力	= 0;
			精神抵抗力	= 0;
			穢れ点		= 0;
			部位数		= 0;
			部位数内訳	= string.Empty;
			コア部位	= string.Empty;
			特殊能力	= string.Empty;
			戦利品		= string.Empty;
			解説		= string.Empty;
		}

		internal 魔物Item Clone()
		{
			魔物Item newItem = new 魔物Item
			{
				Id		= this.Id,
				分類	= this.分類,
				LV		= this.LV,
				名前	= this.名前,
				名称	= this.名称,
				知能	= this.知能,
				知覚	= this.知覚,
				反応	= this.反応,
				言語	= this.言語,
				生息地	= this.生息地,
				知名度	= this.知名度,
				弱点値	= this.弱点値,
				弱点	= this.弱点,
				先制値	= this.先制値,
				移動速度	= this.移動速度,
				生命抵抗力	= this.生命抵抗力,
				精神抵抗力	= this.精神抵抗力,
				穢れ点		= this.穢れ点,
				部位数		= this.部位数,
				部位数内訳	= this.部位数内訳,
				コア部位	= this. コア部位,
				特殊能力	= this.特殊能力,
				戦利品		= this.戦利品,
				解説		= this.解説
			};

			return newItem;
		}
	}
}
