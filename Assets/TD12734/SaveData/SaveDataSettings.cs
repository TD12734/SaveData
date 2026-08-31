using System;
using UnityEngine;

namespace TD12734_SaveDataSettings
{
	public class SaveDataSettings
	{
		/// <summary>
		/// 暗号化と復号化に用いるキーです。
		/// 半角英数字16文字で設定する必要があります。
		/// This is the key used for encryption and decryption. 
		/// It must be set as a 16-character string of half-width alphanumeric characters.
		/// </summary>
		public readonly string AesKey;
		/// <summary>
		/// セーブパスワードの保存に用いるPlayerPrefsのキーとExport○○関数で出力されるファイルの名前(拡張子抜き)です。
		/// These are the PlayerPrefs key used to save the save password and the filename (excluding the extension) output by the Export○○ function.
		/// </summary>
		public readonly string SaveDataName;
		/// <summary>
		/// Export○○関数で出力されるファイルのディレクトリのパスです。
		/// This is the directory path for the file output by the Export○○ function.
		/// </summary>
		public readonly string SaveDataPath;

		/// <summary>
		/// この関数でセーブデータの設定を初期化します。
		/// デフォルトではProductName、PackageName、BundleIdentifierから決定される値(Application.identifierとApplication.persistentDataPath)で設定値を変更しています。
		/// 必要に応じて以下の内容を書き換えて使用してください。
		/// This function initializes the save data settings. 
		/// By default, the settings are configured using values ​​derived from ProductName, PackageName, and BundleIdentifier (specifically, Application.identifier and Application.persistentDataPath). 
		/// Please modify the following content as necessary for your use case.
		/// </summary>
		public SaveDataSettings ()
		{
			string encodedIdentifier = Convert.ToBase64String (System.Text.Encoding.UTF8.GetBytes (Application.identifier));

			AesKey = ("Key9" + encodedIdentifier + "SaveData1234").Substring (0, 16);
			SaveDataName = "SaveData_" + encodedIdentifier;
			SaveDataPath = Application.persistentDataPath;
		}
	}
}
