using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using TD12734_SaveDataSettings;
using UnityEngine;

/// <summary>
/// PlayerPrefsのように、ゲームデータのセーブやロードが行えるクラスです。
/// PlayerPrefsと比較してリストやクラスのセーブ/ロード、JSON/セーブパスワード(復活の呪文)を用いたデータ管理の機能が追加されています。
/// This is a class that allows you to save and load game data, similar to PlayerPrefs.
/// Compared to PlayerPrefs, it adds features such as saving/loading lists and classes, and data management using JSON/save passwords (resurrection spells).
/// </summary>
/// <remarks>
/// 最初に値を設定、取得するタイミングでファイル読み出します。
/// ProductName、PackageName、BundleIdentifierから決定される値(Application.identifierとApplication.persistentDataPath)を変更すると設定も変更されるので注意してください。
/// The file is read when the values ​​are first set or retrieved.
/// Please note that the settings will change if you modify the values ​​derived from ProductName, PackageName, and BundleIdentifier (specifically, `Application.identifier` and `Application.persistentDataPath`).
/// </remarks>
public class SaveData
{
	/// <summary>
	/// SingletonなSaveDatabaseクラスです。
	/// This is a Singleton SaveDatabase class.
	/// </summary>
	private static SaveDataBase savedatabase = null;

	private static SaveDataBase Savedatabase {
		get {
			if (savedatabase == null) {
				savedatabase = new SaveDataBase (new SaveDataSettings ());
			}
			return savedatabase;
		}
	}

	/// <summary>
	/// 指定されたキーにInt型の値を追加します。
	/// Adds an Int value to the specified key.
	/// </summary>
	/// <param name="key">キー</param>
	/// <param name="value">値</param>
	public static void SetInt (string key, int value)
	{
		Savedatabase.SetInt (key, value);
	}

	/// <summary>
	/// 指定されたキーからInt型の値を取得します。
	/// 値がない場合、0を返します。
	/// Retrieves an Int value for the specified key. 
	/// Returns 0 if the value does not exist.
	/// </summary>
	/// <param name="key">キー</param>
	public static int GetInt (string key)
	{
		return Savedatabase.GetInt (key, 0);
	}

	/// <summary>
	/// 指定されたキーからInt型の値を取得します。
	/// 値がない場合、defaultValueの値を返します。
	/// Retrieves an Int value associated with the specified key. 
	/// Returns the defaultValue if the value does not exist.
	/// </summary>
	/// <param name="key">キー</param>
	/// <param name="defaultValue">デフォルトの値</param>
	public static int GetInt (string key, int defaultValue)
	{
		return Savedatabase.GetInt (key, defaultValue);
	}

	/// <summary>
	/// 指定されたキーにFloat型の値を追加します。
	/// Adds a float value to the specified key.
	/// </summary>
	/// <param name="key">キー</param>
	/// <param name="value">値</param>
	public static void SetFloat (string key, float value)
	{
		Savedatabase.SetFloat (key, value);
	}

	/// <summary>
	/// 指定されたキーからFloat型の値を取得します。
	/// 値がない場合、0.0fを返します。
	/// Retrieves a float value associated with the specified key. 
	/// Returns 0.0f if the value does not exist.
	/// </summary>
	/// <param name="key">キー</param>
	public static float GetFloat (string key)
	{
		return Savedatabase.GetFloat (key, 0.0f);
	}

	/// <summary>
	/// 指定されたキーからfloat型の値を取得します。
	/// 値がない場合、defaultValueの値を返します。
	/// Retrieves a float value associated with the specified key. 
	/// Returns the defaultValue if the value does not exist.
	/// </summary>
	/// <param name="key">キー</param>
	/// <param name="defaultValue">デフォルトの値</param>
	public static float GetFloat (string key, float defaultValue)
	{
		return Savedatabase.GetFloat (key, defaultValue);
	}

	/// <summary>
	/// 指定されたキーにString型の値を追加します。
	/// Adds a String value to the specified key.
	/// </summary>
	/// <param name="key">キー</param>
	/// <param name="value">値</param>
	public static void SetString (string key, string value)
	{
		Savedatabase.SetString (key, value);
	}

	/// <summary>
	/// 指定されたキーからString型の値を取得します。
	/// 値がない場合、空の文字列を返します。
	/// Retrieves a String value associated with the specified key. 
	/// Returns an empty string if no value exists.
	/// </summary>
	/// <param name="key">キー</param>
	public static string GetString (string key)
	{
		return Savedatabase.GetString (key, "");
	}

	/// <summary>
	/// 指定されたキーからString型の値を取得します。
	/// 値がない場合、defaultValueの値を返します。
	/// Retrieves a String value associated with the specified key. 
	/// Returns the defaultValue if the value does not exist.
	/// </summary>
	/// <param name="key">キー</param>
	/// <param name="defaultValue">デフォルトの値</param>
	public static string GetString (string key, string defaultValue)
	{
		return Savedatabase.GetString (key, defaultValue);
	}

	/// <summary>
	/// 指定したキーにT型のリストを追加します。
	/// TがString型、Int型、Float型以外の場合、うまく追加できない場合があります。
	/// Adds a list of type T to the specified key. 
	/// If T is not a String, Int, or Float type, the addition may not succeed.
	/// </summary>
	/// <typeparam name="T">ジェネリック型</typeparam>
	/// <param name="key">キー</param>
	/// <param name="value">値</param>
	public static void SetList<T> (string key, List<T> value)
	{
		Savedatabase.SetList<T> (key, value);
	}

	/// <summary>
	/// 指定したキーからT型のリストを取得します。
	/// 値がない場合、new Listを返します。
	/// Retrieves a list of type T for the specified key. 
	/// Returns a new List if no value exists.
	/// </summary>
	/// <typeparam name="T">ジェネリック型</typeparam>
	/// <param name="key">キー</param>
	public static List<T> GetList<T> (string key)
	{
		return Savedatabase.GetList<T> (key, new List<T> ());
	}

	/// <summary>
	/// 指定したキーからT型のリストを取得します。
	/// 値がない場合、defaultValueの値を返します。
	/// Retrieves a list of type T from the specified key. 
	/// Returns the defaultValue if no value exists.
	/// </summary>
	/// <typeparam name="T">ジェネリック型</typeparam>
	/// <param name="key">キー</param>
	/// <param name="defaultValue">デフォルトの値</param>
	public static List<T> GetList<T> (string key, List<T> defaultValue)
	{
		return Savedatabase.GetList<T> (key, defaultValue);
	}

	/// <summary>
	/// 指定したキーにT型のクラスを追加します。
	/// クラスのいずれかのフィールドの型がString型、Int型、Float型以外の場合、うまく追加できない場合があります。
	/// Adds a class of type T to the specified key. 
	/// If the type of any of the class's fields is anything other than String, Int, or Float, it may not be added successfully.
	/// </summary>
	/// <typeparam name="T">ジェネリッククラス</typeparam>
	/// <param name="key">キー</param>
	/// <param name="value">値</param>
	public static void SetClass<T> (string key, T value) where T : class, new()
	{
		Savedatabase.SetClass<T> (key, value);
	}

	/// <summary>
	/// 指定したキーからT型のクラスを取得します。
	/// 値がない場合、defaultValueの値を返します。
	/// defaultValueは省略できません。
	/// Retrieves an object of type T associated with the specified key. 
	/// Returns the value of defaultValue if no value exists. 
	/// defaultValue cannot be omitted.
	/// </summary>
	/// <typeparam name="T">ジェネリッククラス</typeparam>
	/// <param name="key">キー</param>
	/// <param name="defaultValue">デフォルトの値</param>
	public static T GetClass<T> (string key, T defaultValue) where T : class, new()
	{
		return Savedatabase.GetClass (key, defaultValue);
	}

	/// <summary>
	/// セーブデータ内にキーが存在する場合はtrueを返します。
	/// Returns true if the key exists in the save data.
	/// </summary>
	/// <param name="key">キー</param>
	public static bool HasKey (string key)
	{
		return Savedatabase.HasKey (key);
	}

	/// <summary>
	/// 指定したキーを持つ値を セーブデータから削除します。
	/// Removes the value with the specified key from the save data.
	/// </summary>
	/// <param name="key">キー</param>
	public static void DeleteKey (string key)
	{
		Savedatabase.DeleteKey (key);
	}

	/// <summary>
	/// セーブデータからすべてのキーと値を削除します。
	/// Removes all keys and values ​​from the save data.
	/// </summary>
	public static void DeleteAll ()
	{
		Savedatabase.DeleteAll ();
	}

	/// <summary>
	/// セーブデータをセーブパスワードに変換し、PlayerPrefsに保存します。
	/// その後、PlayerPrefs.Save ()も呼び出します。
	/// Converts the save data into a save password and saves it to PlayerPrefs. 
	/// Then, it also calls PlayerPrefs.Save().
	/// </summary>
	public static void Save ()
	{
		Savedatabase.Save ();
	}

	/// <summary>
	/// セーブデータを明示的にロードします。
	/// Explicitly load the save data.
	/// </summary>
	public static void Load ()
	{
		Savedatabase.Load ();
	}

	/// <summary>
	/// セーブデータに格納されたキーの一覧を取得します。
	/// Retrieves the list of keys stored in the save data.
	/// </summary>
	public static List<string> GetKeys ()
	{
		return Savedatabase.GetKeys ();
	}

	/// <summary>
	/// セーブデータに格納されたキーと値の一覧をJSONとして取得します。
	/// Retrieves the list of key-value pairs stored in the save data as JSON.
	/// </summary>
	public static string GetJson ()
	{
		return Savedatabase.GetJson ();
	}

	/// <summary>
	/// セーブデータに格納されたキーと値の一覧をセーブパスワード(復活の呪文)として取得します。
	/// Retrieves the list of key-value pairs stored in the save data as a save password (resurrection spell).
	/// </summary>
	public static string GetSavePassword ()
	{
		return Savedatabase.GetSavePassword ();
	}

	/// <summary>
	/// セーブパスワードの保存に用いるPlayerPrefsのキーを取得します。
	/// Retrieves the PlayerPrefs key used to store the save password.
	/// </summary>
	public static string GetSaveDataName ()
	{
		return Savedatabase.GetSaveDataName ();
	}

	/// <summary>
	/// ExportJsonFileで出力されるファイルのパスを取得します。
	/// Retrieves the path of the file output by ExportJsonFile.
	/// </summary>
	public static string GetJsonFilePath ()
	{
		return Savedatabase.GetJsonFilePath ();
	}

	/// <summary>
	/// ExportSavePasswordFileで出力されるファイルのパスを取得します。
	/// Retrieves the path of the file output by ExportSavePasswordFile.
	/// </summary>
	public static string GetSavePasswordFilePath ()
	{
		return Savedatabase.GetSavePasswordFilePath ();
	}

	/// <summary>
	/// セーブデータのJSONファイルを出力します。
	/// Outputs the save data as a JSON file.
	/// </summary>
	public static void ExportJsonFile ()
	{
		Savedatabase.ExportJsonFile ();
	}

	/// <summary>
	/// セーブパスワードを記載したテキストファイルを出力します。
	/// Outputs a text file containing the save password.
	/// </summary>
	public static void ExportSavePasswordFile ()
	{
		Savedatabase.ExportSavePasswordFile ();
	}

	/// <summary>
	/// 現在のセーブデータを引数のJSONで上書きします。
	/// 上書きに成功したらtrueを返し、上書きに失敗したりセーブデータの初期化が発生したらセーブデータを上書きせずfalseを返します。
	/// 第二引数が無い場合はセーブデータの検証は行いません。
	/// Overwrites the current save data with the JSON provided as an argument. 
	/// Returns true if the overwrite succeeds; returns false without overwriting the save data if the overwrite fails or if save data initialization occurs. 
	/// Save data validation is not performed if the second argument is omitted.
	/// </summary>
	/// <param name="newJson"></param>
	public static bool OverwriteWithJson (string newJson)
	{
		return Savedatabase.OverwriteWithJson (newJson, null);
	}

	/// <summary>
	/// 現在のセーブデータを引数のJSONで上書きします。
	/// 上書き後に第二引数の関数で検証を行い、trueが返ってきたら検証成功としてセーブデータを上書きします。
	/// 上書きに成功したらtrueを返し、上書きや検証に失敗したりセーブデータの初期化が発生したらセーブデータを上書きせずfalseを返します。
	/// Overwrites the current save data with the provided JSON. 
	/// After overwriting, validation is performed using the function passed as the second argument; if that function returns true, the save data is successfully overwritten. 
	/// Returns true if the overwrite succeeds; returns false—without overwriting the save data—if the overwrite or validation fails, or if the save data is initialized.
	/// </summary>
	/// <param name="newJson"></param>
	/// <param name="verificationFunc"></param>
	public static bool OverwriteWithJson (string newJson, System.Func<bool> verificationFunc)
	{
		return Savedatabase.OverwriteWithJson (newJson, verificationFunc);
	}

	/// <summary>
	/// 現在のセーブデータを引数のセーブパスワードで上書きします。
	/// 成功したらtrueを返し、失敗したりセーブデータの初期化が発生したらセーブデータを上書きせずfalseを返します。
	/// 第二引数が無い場合はセーブデータの検証は行いません。
	/// Overwrites the current save data using the save password provided as an argument. 
	/// Returns true on success; returns false without overwriting the save data if it fails or if save data initialization occurs. 
	/// Save data verification is not performed if the second argument is omitted.
	/// </summary>
	/// <param name="newSavePassword"></param>
	public static bool OverwriteWithSavePassword (string newSavePassword)
	{
		return Savedatabase.OverwriteWithSavePassword (newSavePassword, null);
	}

	/// <summary>
	/// 現在のセーブデータを引数のセーブパスワードで上書きします。
	/// 上書き後に第二引数の関数で検証を行い、trueが返ってきたら検証成功としてセーブデータを上書きします。
	/// 上書きに成功したらtrueを返し、上書きや検証に失敗したりセーブデータの初期化が発生したらセーブデータを上書きせずfalseを返します。
	/// Overwrites the current save data using the save password provided as the first argument. 
	/// After overwriting, it performs verification using the function provided as the second argument; if that function returns true, the save data is successfully overwritten. 
	/// Returns true if the overwrite succeeds; returns false without overwriting the save data if the overwrite or verification fails, or if the save data is initialized.
	/// </summary>
	/// <param name="newSavePassword"></param>
	/// <param name="verificationFunc"></param>
	public static bool OverwriteWithSavePassword (string newSavePassword, System.Func<bool> verificationFunc)
	{
		return Savedatabase.OverwriteWithSavePassword (newSavePassword, verificationFunc);
	}

	[Serializable]
	private class SaveDataBase
	{
		/// <summary>
		/// セーブデータ周りの設定です。
		/// </summary>
		private readonly SaveDataSettings settings;
		/// <summary>
		/// keyとJSON文字列を格納します。
		/// </summary>
		private Dictionary<string, string> saveDictionary;
		/// <summary>
		/// 暗号化と復号化に用いる初期ベクトル(initialization vector)の長さです。
		/// </summary>
		private const int ivLength = 16;

		public SaveDataBase (SaveDataSettings _settings)
		{
			settings = _settings;
			saveDictionary = new Dictionary<string, string> ();
			Load ();
		}

		public void SetInt (string key, int value)
		{
			KeyCheck (key);
			saveDictionary [key] = value.ToString ();
		}

		public int GetInt (string key, int defaultValue)
		{
			KeyCheck (key);
			if (!saveDictionary.ContainsKey (key))
			{
				return defaultValue;
			}
			if (!int.TryParse (saveDictionary [key], out int ret)) {
				ret = 0;
			}
			return ret;
		}

		public void SetFloat (string key, float value)
		{
			KeyCheck (key);
			saveDictionary [key] = value.ToString (CultureInfo.InvariantCulture);
		}

		public float GetFloat (string key, float defaultValue)
		{
			KeyCheck (key);
			if (!saveDictionary.ContainsKey (key))
			{
				return defaultValue;
			}
			if (!float.TryParse (saveDictionary [key], NumberStyles.Float, CultureInfo.InvariantCulture, out float ret)) {
				ret = 0.0f;
			}
			return ret;
		}

		public void SetString (string key, string value)
		{
			KeyCheck (key);
			saveDictionary[key] = value;
		}

		public string GetString (string key, string defaultValue)
		{
			KeyCheck (key);
			if (!saveDictionary.ContainsKey (key))
			{
				return defaultValue;
			}
			return saveDictionary[key];
		}

		public void SetList<T> (string key, List<T> list)
		{
			KeyCheck (key);
			Serialization<T> serializableList = new Serialization<T> (list);
			string json = JsonUtility.ToJson (serializableList);
			saveDictionary[key] = json;
		}

		public List<T> GetList<T> (string key, List<T> defaultValue)
		{
			KeyCheck (key);
			if (!saveDictionary.ContainsKey (key))
			{
				return defaultValue;
			}
			string json = saveDictionary[key];
			Serialization<T> deserializeList = JsonUtility.FromJson<Serialization<T>> (json);
			if (deserializeList == null)
			{
				return defaultValue;
			}
			return deserializeList.ToList ();
		}

		public void SetClass<T> (string key, T obj) where T : class, new()
		{
			KeyCheck (key);
			string json = JsonUtility.ToJson (obj);
			saveDictionary[key] = json;
		}

		public T GetClass<T> (string key, T defaultValue) where T : class, new()
		{
			KeyCheck (key);
			if (!saveDictionary.ContainsKey (key))
			{
				return defaultValue;
			}

			string json = saveDictionary[key];
			T obj = JsonUtility.FromJson<T> (json);
			if (obj == null)
			{
				return defaultValue;
			}
			return obj;

		}

		public bool HasKey (string key)
		{
			return saveDictionary.ContainsKey (key);
		}

		public void DeleteKey (string key)
		{
			KeyCheck (key);
			if (saveDictionary.ContainsKey (key))
			{
				saveDictionary.Remove (key);
			}

		}

		public void DeleteAll ()
		{
			saveDictionary.Clear ();
			Save ();
		}

		public void Save ()
		{
			string savePassword = GetSavePassword ();
			if (!string.IsNullOrEmpty (savePassword))
			{
				PlayerPrefs.SetString (GetSaveDataName (), savePassword);
			}
			PlayerPrefs.Save ();
		}

		public void Load ()
		{
			string savePassword = PlayerPrefs.GetString (GetSaveDataName ());
			MakeDictionary (savePassword);
		}

		public List<string> GetKeys ()
		{
			return saveDictionary.Keys.ToList<string> ();
		}

		public string GetJson ()
		{
			Serialization<string, string> serialDict = new Serialization<string, string> (saveDictionary);
			serialDict.OnBeforeSerialize ();
			return JsonUtility.ToJson (serialDict);
		}

		public string GetSavePassword ()
		{
			return Encrypt (GetJson ());
		}

		public string GetSaveDataName ()
		{
			return settings.SaveDataName;
		}

		public string GetJsonFilePath ()
		{
			return settings.SaveDataPath + "/" + settings.SaveDataName + ".json";
		}

		public string GetSavePasswordFilePath ()
		{
			return settings.SaveDataPath + "/" + settings.SaveDataName + ".txt";
		}

		public void ExportJsonFile ()
		{
			CheckFileDirectory ();
			using StreamWriter writer = new StreamWriter (GetJsonFilePath (), false, Encoding.GetEncoding ("utf-8"));
			writer.WriteLine (GetJson ());
		}

		public void ExportSavePasswordFile ()
		{
			CheckFileDirectory ();
			using StreamWriter writer = new StreamWriter (GetSavePasswordFilePath (), false, Encoding.GetEncoding ("utf-8"));
			writer.WriteLine (GetSavePassword ());
		}

		public bool OverwriteWithJson (string newJson, System.Func<bool> verificationFunc)
		{
			bool success;
			try
			{
				MakeDictionary (Encrypt (newJson));
				success = saveDictionary.Count > 0;
				if (success && verificationFunc != null)
				{
					success = verificationFunc ();
				}
			}
			catch
			{
				success = false;
			}
			if (!success)
			{
				Load ();
			}
			return success;
		}

		public bool OverwriteWithSavePassword (string newSavePassword, System.Func<bool> verificationFunc)
		{
			bool success;
			try
			{
				MakeDictionary (newSavePassword);
				success = saveDictionary.Count > 0;
				if (success && verificationFunc != null)
				{
					success = verificationFunc ();
				}
			}
			catch
			{
				success = false;
			}
			if (!success)
			{
				Load ();
			}
			return success;
		}

		/// <summary>
		/// ファイル出力先ディレクトリがあるか調べ、無ければ作成します。
		/// </summary>
		private void CheckFileDirectory ()
		{
			if (!Directory.Exists (settings.SaveDataPath))
			{
				Directory.CreateDirectory (settings.SaveDataPath);
			}
		}

		private void MakeDictionary (string SavePassword)
		{
			if (!string.IsNullOrEmpty (SavePassword))
			{
				if (saveDictionary != null)
				{
					Serialization<string, string> sDict = JsonUtility.FromJson<Serialization<string, string>> (Decrypt (SavePassword));
					if (sDict != null)
					{
						sDict.OnAfterDeserialize ();
						saveDictionary = sDict.ToDictionary ();
					}
					else
					{
						saveDictionary = new Dictionary<string, string> ();
					}
				}
			}
			else
			{
				saveDictionary = new Dictionary<string, string> ();
			}
		}

		/// <summary>
		/// キーに不正がないかチェックします。
		/// </summary>
		private void KeyCheck (string key)
		{
			if (string.IsNullOrEmpty (key)) {
				throw new ArgumentException ("invalid key!!");
			}
		}

		/// <summary>
		/// 暗号化します。
		/// </summary>
		private string Encrypt(string text)
		{
			using Aes aes = Aes.Create ();
			aes.BlockSize = 128;
			aes.KeySize = 128;
			aes.Padding = PaddingMode.PKCS7;
			aes.Mode = CipherMode.CBC;
			aes.Key = Encoding.UTF8.GetBytes (settings.AesKey);
			aes.GenerateIV ();

			using ICryptoTransform encrypt = aes.CreateEncryptor ();
			using MemoryStream memoryStream = new MemoryStream ();
			using CryptoStream cryptStream = new CryptoStream (memoryStream, encrypt, CryptoStreamMode.Write);
			
			byte[] textBytes = Encoding.UTF8.GetBytes (text);

			cryptStream.Write (textBytes, 0, textBytes.Length);
			cryptStream.FlushFinalBlock ();

			byte[] encrypted = memoryStream.ToArray ();
			byte[] result = new byte[aes.IV.Length + encrypted.Length];

			Buffer.BlockCopy (
				aes.IV,
				0,
				result,
				0,
				aes.IV.Length
			);
			Buffer.BlockCopy (
				encrypted,
				0,
				result,
				aes.IV.Length,
				encrypted.Length
			);

			return Convert.ToBase64String (result);
		}

		/// <summary>
		/// 復号化します。
		/// </summary>
		private string Decrypt(string cryptText)
		{
			if (cryptText.Length % 4 != 0)
			{
				return null;
			}

			try
			{
				byte[] data = Convert.FromBase64String (cryptText);

				if (data.Length <= ivLength)
				{
					return null;
				}

				byte[] iv = new byte[ivLength];
				byte[] encrypted = new byte[data.Length - ivLength];

				Buffer.BlockCopy (
					data,
					0,
					iv,
					0,
					ivLength
				);
				Buffer.BlockCopy (
					data,
					ivLength,
					encrypted,
					0,
					encrypted.Length
				);

				using Aes aes = Aes.Create ();
				aes.BlockSize = 128;
				aes.KeySize = 128;
				aes.Padding = PaddingMode.PKCS7;
				aes.Mode = CipherMode.CBC;
				aes.Key = Encoding.UTF8.GetBytes (settings.AesKey);
				aes.IV = iv;

				using ICryptoTransform decryptor = aes.CreateDecryptor ();
				using MemoryStream memoryStream = new MemoryStream (encrypted);
				using CryptoStream cryptoStream = new CryptoStream (memoryStream, decryptor, CryptoStreamMode.Read);
				using MemoryStream planeTextStream = new MemoryStream ();

				cryptoStream.CopyTo (planeTextStream);

				return Encoding.UTF8.GetString (planeTextStream.ToArray ());
			}
			catch
			{
				return null;
			}
		}
	}

	// List<T>
	[Serializable]
	private class Serialization<T>
	{
		public List<T> target;

		public List<T> ToList ()
		{
			return target;
		}

		public Serialization ()
		{
		}

		public Serialization (List<T> target)
		{
			this.target = target;
		}
	}
	// Dictionary<TKey, TValue>
	[Serializable]
	private class Serialization<TKey, TValue>
	{
		public List<TKey> keys;
		public List<TValue> values;
		private Dictionary<TKey, TValue> target;

		public Dictionary<TKey, TValue> ToDictionary ()
		{
			return target;
		}

		public Serialization ()
		{
		}

		public Serialization (Dictionary<TKey, TValue> target)
		{
			this.target = target;
		}

		public void OnBeforeSerialize ()
		{
			keys = new List<TKey> (target.Keys);
			values = new List<TValue> (target.Values);
		}

		public void OnAfterDeserialize ()
		{
			int count = Math.Min (keys.Count, values.Count);
			target = new Dictionary<TKey, TValue> (count);
			Enumerable.Range (0, count).ToList ().ForEach (i => target.Add (keys [i], values [i]));
		}
	}
}