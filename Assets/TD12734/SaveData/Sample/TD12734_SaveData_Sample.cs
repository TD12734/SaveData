using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

public class TD12734_SaveData_Sample : MonoBehaviour
{
	[SerializeField] private Text KeyText;
	[SerializeField] private Text ValueText;

	private const string IntKey = "Suwako_Level";
	private const string FloatKey = "Youmu_ATK";
	private const string StringKey = "Koakuma_Book";
	private const string ListKey = "Reimu_Osaisen";
	private const string ClassKey = "Marisa_Kinoko";

	private readonly string[] KinokoNames = new string[] { "椎茸", "松茸", "舞茸", "えのき", "しめじ", "トリュフ", "超マッシュルーム", "リアルキノコ" };

	private class Kinoko
	{
		public string Name;
		public int Count;

		public string GetMarisaComment ()
		{
			return Name + "を" + Count.ToString () + "だけ収穫したぜ！";
		}
	}

	private void Awake ()
	{
		GetJson ();
	}

	private void ChangeText (string key, string value)
	{
		KeyText.text = key;
		ValueText.text = value;
	}

	public void SetInt ()
	{
		SaveData.SetInt (IntKey, Random.Range (1, 101));
		GetInt ();
	}

	public void GetInt ()
	{
		ChangeText (IntKey, SaveData.GetInt (IntKey).ToString ());
	}

	public void DeleteInt ()
	{
		SaveData.DeleteKey (IntKey);
		GetInt ();
	}

	public void SetFloat ()
	{
		SaveData.SetFloat (FloatKey, Random.Range (1.1f, 99.9f));
		GetFloat ();
	}

	public void GetFloat ()
	{
		ChangeText (FloatKey, SaveData.GetFloat (FloatKey).ToString ());
	}

	public void DeleteFloat ()
	{
		SaveData.DeleteKey (FloatKey);
		GetFloat ();
	}

	public void SetString ()
	{
		SaveData.SetString (StringKey, "Book No." + Random.Range (1, 667).ToString ());
		GetString ();
	}

	public void GetString ()
	{
		ChangeText (StringKey, SaveData.GetString (StringKey));
	}

	public void DeleteString ()
	{
		SaveData.DeleteKey (StringKey);
		GetString ();
	}

	public void SetList ()
	{
		List<int> list = new List<int> ();
		int listCount = Random.Range (1, 11);
		for(int i = 0; i < listCount; i++)
		{
			list.Add (Random.Range (1, 101));
		}
		SaveData.SetList (ListKey, list);
		GetList ();
	}

	public void GetList ()
	{
		ChangeText (ListKey, string.Join (",", SaveData.GetList<int> (ListKey)));
	}

	public void DeleteList ()
	{
		SaveData.DeleteKey (ListKey);
		GetList ();
	}

	public void SetClass ()
	{
		SaveData.SetClass (ClassKey, new Kinoko () { Name = KinokoNames[Random.Range (0, KinokoNames.Length)], Count = Random.Range (1, 21) });
		GetClass ();
	}

	public void GetClass ()
	{
		ChangeText (ClassKey, SaveData.GetClass (ClassKey, new Kinoko () { Name = "ニセクロハツ", Count = 1 }).GetMarisaComment ());
	}

	public void DeleteClass ()
	{
		SaveData.DeleteKey (ClassKey);
		GetClass ();
	}

	public void GetKeys ()
	{
		ChangeText ("GetKeys", string.Join (",", SaveData.GetKeys ()));
	}

	public void GetJson ()
	{
		ChangeText ("GetJson", SaveData.GetJson ());
	}

	public void GetSavePassword ()
	{
		ChangeText ("GetSavePassword", SaveData.GetSavePassword ());
	}

	public void GetSaveDataName ()
	{
		ChangeText ("GetSaveDataName", SaveData.GetSaveDataName ());
	}

	public void GetJsonFilePath ()
	{
		ChangeText ("GetJsonFilePath", SaveData.GetJsonFilePath ());
	}

	public void GetSavePasswordFilePath ()
	{
		ChangeText ("GetSavePasswordFilePath", SaveData.GetSavePasswordFilePath ());
	}

	public void ExportJsonFile ()
	{
		SaveData.ExportJsonFile ();
		ChangeText ("ExportJsonFile", "path:" + SaveData.GetJsonFilePath ());
	}

	public void ExportSavePasswordFile ()
	{
		SaveData.ExportSavePasswordFile ();
		ChangeText ("ExportSavePasswordFile", "path:" + SaveData.GetSavePasswordFilePath ());
	}

	public void OverwriteWithJson ()
	{
		string json = "{\"keys\":[\"Suwako_Level\",\"Koakuma_Book\",\"Youmu_ATK\",\"Reimu_Osaisen\",\"Marisa_Kinoko\"],\"values\":[\"27\",\"Book No.87\",\"33.15679\",\"{\\\"target\\\":[34,80,83,68,24,53,89,86]}\",\"{\\\"Name\\\":\\\"舞茸\\\",\\\"Count\\\":9}\"]}";
		bool success = SaveData.OverwriteWithJson (json, delegate {
			return SaveData.GetInt (IntKey) > 0 && SaveData.GetInt (IntKey) <= 100;
		});
		ChangeText ("OverwriteWithJson", "success:" + success + ",json:" + json);
	}

	public void OverwriteWithSavePassword ()
	{
		string savePassword = "";
		if (File.Exists (SaveData.GetSavePasswordFilePath ()))
		{
			using StreamReader sr = new StreamReader (SaveData.GetSavePasswordFilePath (), Encoding.GetEncoding ("utf-8"));
			savePassword = sr.ReadLine ();
		}
		bool success = SaveData.OverwriteWithSavePassword (savePassword, delegate {
			return SaveData.GetFloat (FloatKey) > 0 && SaveData.GetFloat (FloatKey) <= 100;
		});
		ChangeText ("OverwriteWithSavePassword", "success:" + success + ",savePassword:" + savePassword);
	}

	public void Save ()
	{
		SaveData.Save ();
	}

	public void DeleteAll ()
	{
		SaveData.DeleteAll ();
		GetJson ();
	}
}
