# SaveData Package
## Overview
https://github.com/TD12734/SaveData

`SaveData` is a Unity package that implements the following features in addition to standard PlayerPrefs functionality:

- Saving/loading Lists and Classes
- Encrypting/decrypting save data using AES
- Retrieving save data as a JSON string
- Overwriting save data by passing a JSON string
- Exporting save data as a JSON file
- Retrieving save data as a "save password" (encrypted save data string)
- Overwriting save data by passing a save password
- Exporting save data as a text file containing the save password

The usage—including API calls and arguments—is exactly the same as that of PlayerPrefs, as shown below:

```cs
// PlayerPrefs
PlayerPrefs.SetInt ("IntKey", 10);
PlayerPrefs.SetFloat ("FloatKey", 5.5f);
PlayerPrefs.Save ();

// SaveData
SaveData.SetInt ("IntKey", 10);
SaveData.SetFloat ("FloatKey", 5.5f);
SaveData.Save ();
```

In addition to the above, SaveData supports Lists and Classes, as well as JSON strings and save passwords.

```cs
SaveData.SetList ("ListKey", new List<int> () { 1, 2, 3 });
SaveData.OverwriteWithJson ("{"keys":["IntKey","FloatKey"],"values":["10","5.5"]}");
SaveData.ExportJsonFile ();
Debug.Log (SaveData.GetSavePassword ()); // abc...
```

To use this package, please import at least the following two files from `SaveData.unitypackage`:

- SaveData.cs
- SaveDataSettings.cs

## API
### SetInt
```cs
public static void SetInt (string key, int value)
```
Stores an `int` value associated with the specified key.
It can be used just like the PlayerPrefs API.

### GetInt
```cs
public static int GetInt (string key)
public static int GetInt (string key, int defaultValue)
```
Retrieves an `int` value associated with the specified key.
If the value cannot be retrieved, it returns the value of the second argument (default is 0).
It can be used just like the PlayerPrefs API.

### SetFloat
```cs
public static void SetFloat (string key, float value)
```
Stores a `float` value associated with the specified key.
It can be used just like the PlayerPrefs API.

### GetFloat
```cs
public static float GetFloat (string key)
public static float GetFloat (string key, float defaultValue)
```
Retrieves a `float` value associated with the specified key.
If the value cannot be retrieved, it returns the value of the second argument (default is 0.0f).
It can be used just like the PlayerPrefs API. ### SetString
```cs
public static void SetString (string key, string value)
```
Adds a string value associated with the specified key.
It can be used in the same way as the PlayerPrefs API.

### GetString
```cs
public static string GetString (string key)
public static string GetString (string key, string defaultValue)
```
Retrieves a string value associated with the specified key.
If the value cannot be retrieved, it returns the value of the second argument (default is an empty string).
It can be used in the same way as the PlayerPrefs API.

### SetList
```cs
public static void SetList<T> (string key, List<T> value)
```
Adds a list of type T associated with the specified key.
If T is not a String, Int, or Float type, it may not be added correctly.

### GetList
```cs
public static List<T> GetList<T> (string key)
public static List<T> GetList<T> (string key, List<T> defaultValue)
```
Retrieves a list of type T associated with the specified key.
If the value cannot be retrieved, it returns the value of the second argument (default is `new List<T> ()`).

### SetClass
```cs
public static void SetClass<T> (string key, T value) where T : class, new()
```
Adds a class of type T associated with the specified key.
If any field within the class is not a String, Int, or Float type, it may not be added correctly.

### GetClass
```cs
public static T GetClass<T> (string key, T defaultValue) where T : class, new()
```
Retrieves a class of type T associated with the specified key.
If the value cannot be retrieved, it returns the value of the second argument (which is mandatory).

### HasKey
```cs
public static bool HasKey (string key)
```
Returns true if the key exists in the save data.
It can be used in the same way as the PlayerPrefs API.

### DeleteKey
```cs
public static void DeleteKey (string key)
```
Deletes the value associated with the specified key from the save data.
It can be used in the same way as the PlayerPrefs API. ### DeleteAll
```cs
public static void DeleteAll ()
```
Deletes all keys and values ​​from the save data.
It can be used in the same way as the PlayerPrefs API, but it does not delete values ​​from PlayerPrefs itself.
It effectively resets the save password stored via `PlayerPrefs.SetString`.

### Save
```cs
public static void Save ()
```
Converts the save data into a save password and saves it to PlayerPrefs.
It then calls `PlayerPrefs.Save()`.
It can be used in the same way as the PlayerPrefs API.

### Load
```cs
public static void Load ()
```
Explicitly loads the save data.
This is also called automatically when `SaveData` is initialized.

### GetKeys
```cs
public static List<string> GetKeys ()
```
Retrieves a list of keys stored in the save data.

### GetJson
```cs
public static string GetJson ()
```
Retrieves the list of keys and values ​​stored in the save data as a JSON string.

### GetSavePassword
```cs
public static string GetSavePassword ()
```
Retrieves the list of keys and values ​​stored in the save data as a save password (resurrection spell).

### GetSaveDataName
```cs
public static string GetSaveDataName ()
```

Retrieves the PlayerPrefs key used to store the save password.

### GetJsonFilePath
```cs
public static string GetJsonFilePath ()
```

Retrieves the file path for the file output by `ExportJsonFile`.

### GetSavePasswordFilePath
```cs
public static string GetSavePasswordFilePath ()
```

Retrieves the file path for the file output by `ExportSavePasswordFile`.

### ExportJsonFile
```cs
public static void ExportJsonFile ()
```
Exports the save data as a JSON file.

### ExportSavePasswordFile
```cs
public static void ExportSavePasswordFile ()
```
Exports a text file containing the save password. ### OverwriteWithJson
```cs
public static bool OverwriteWithJson (string newJson)
public static bool OverwriteWithJson (string newJson, System.Func<bool> verificationFunc)
```
Overwrites the current save data with the provided JSON string.
After the overwrite, the function passed as the second argument is executed for verification; if it returns `true`, the verification is considered successful and the save data is updated.
If the second argument is omitted, no verification of the save data is performed.
Returns `true` if the overwrite succeeds; returns `false` without overwriting the save data if the overwrite or verification fails, or if save data initialization occurs.
To perform verification, please set the second argument as shown below:

```cs
string json = "...";
SaveData.OverwriteWithJson (json, delegate {
	return SaveData.GetInt ("IntKey") > 0 && SaveData.GetInt ("IntKey") <= 100;
});
```

### OverwriteWithSavePassword
```cs
public static bool OverwriteWithSavePassword (string newSavePassword)
public static bool OverwriteWithSavePassword (string newSavePassword, System.Func<bool> verificationFunc)
```
Overwrites the current save data using the provided save password.
After the overwrite, the function passed as the second argument is executed for verification; if it returns `true`, the verification is considered successful and the save data is updated.
If the second argument is omitted, no verification of the save data is performed.
Returns `true` if the overwrite succeeds; returns `false` without overwriting the save data if the overwrite or verification fails, or if save data initialization occurs.
To perform verification, please set the second argument as shown below:

```cs
string savePassword = "...";
SaveData.OverwriteWithSavePassword (savePassword, delegate {
	return SaveData.GetInt ("IntKey") > 0 && SaveData.GetInt ("IntKey") <= 100;
});
```

## Configuration Changes
The following settings are available in `SaveDataSettings.cs`:

- AesKey (encryption/decryption key)
- SaveDataName (the PlayerPrefs key used to store the save password and the filename—excluding the extension—output by the Export○○ function)
- SaveDataPath (directory path for files output by Export○○ functions)

The setting above is automatically determined based on `Application.identifier` and `Application.persistentDataPath`.
If you wish to change this setting—for instance, due to security concerns—please modify this file.

## AES Settings and Save Passwords
Even if the save data is identical, the save password string will differ each time.
This is because an IV (Initialization Vector) is randomly generated during AES encryption.
While using a fixed IV value would result in the same save password for identical save data, random generation is used instead due to security considerations.

## Sample
You can verify functionality using `Sample/Sample.unity`.
The `Unity UI` package is required to run the sample.
You can check the behavior of various APIs by pressing the UI buttons.