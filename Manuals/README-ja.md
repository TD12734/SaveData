# SaveDataパッケージ
## 概要
https://github.com/TD12734/SaveData

`SaveData` はPlayerPrefsの機能に加え、以下の機能を実装したUnityパッケージです。

- List、Classのセーブ/ロード
- `AES` を用いたセーブデータの暗号化/復号化
- セーブデータをJSON文字列として取得
- JSON文字列を渡してセーブデータを上書き
- セーブデータをJSONファイルとして出力
- セーブデータをセーブパスワード(暗号化されたセーブデータ)として取得
- セーブパスワードを渡してセーブデータを上書き
- セーブデータをセーブパスワードが記載されたtxtファイルとして出力

PlayerPrefsに存在するAPIの叩き方や引数などの使用感は以下のように、PlayerPrefsと全く同じです。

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

SaveDataでは上記に加え、List/Classの対応やJSON文字列/セーブパスワードの対応もなされています。

```cs
SaveData.SetList ("ListKey", new List<int> () { 1, 2, 3 });
SaveData.OverwriteWithJson ("{"keys":["IntKey","FloatKey"],"values":["10","5.5"]}");
SaveData.ExportJsonFile ();
Debug.Log (SaveData.GetSavePassword ()); // abc...
```

使用の際は `SaveData.unitypackage` から最低限、以下の2ファイルをインポートしてください。

- SaveData.cs
- SaveDataSettings.cs

## API
### SetInt
```cs
public static void SetInt (string key, int value)
```
指定されたキーにInt型の値を追加します。
PlayerPrefsのAPIと同じ感覚で使用可能です。

### GetInt
```cs
public static int GetInt (string key)
public static int GetInt (string key, int defaultValue)
```
指定されたキーからInt型の値を取得します。
値が取得できなかった場合は第二引数の値(デフォルト0)を取得します。
PlayerPrefsのAPIと同じ感覚で使用可能です。

### SetFloat
```cs
public static void SetFloat (string key, float value)
```
指定されたキーにFloat型の値を追加します。
PlayerPrefsのAPIと同じ感覚で使用可能です。

### GetFloat
```cs
public static float GetFloat (string key)
public static float GetFloat (string key, float defaultValue)
```
指定されたキーからfloat型の値を取得します。
値が取得できなかった場合は第二引数の値(デフォルト0.0f)を取得します。
PlayerPrefsのAPIと同じ感覚で使用可能です。

### SetString
```cs
public static void SetString (string key, string value)
```
指定されたキーにString型の値を追加します。
PlayerPrefsのAPIと同じ感覚で使用可能です。

### GetString
```cs
public static string GetString (string key)
public static string GetString (string key, string defaultValue)
```
指定されたキーからString型の値を取得します。
値が取得できなかった場合は第二引数の値(デフォルト空白文字列)を取得します。
PlayerPrefsのAPIと同じ感覚で使用可能です。

### SetList
```cs
public static void SetList<T> (string key, List<T> value)
```
指定したキーにT型のリストを追加します。
TがString型、Int型、Float型以外の場合、うまく追加できない場合があります。

### GetList
```cs
public static List<T> GetList<T> (string key)
public static List<T> GetList<T> (string key, List<T> defaultValue)
```
指定したキーからT型のリストを取得します。
値が取得できなかった場合は第二引数の値(デフォルト`new List<T> ()`)を取得します。

### SetClass
```cs
public static void SetClass<T> (string key, T value) where T : class, new()
```
指定したキーにT型のクラスを追加します。
クラスのいずれかのフィールドの型がString型、Int型、Float型以外の場合、うまく追加できない場合があります。

### GetClass
```cs
public static T GetClass<T> (string key, T defaultValue) where T : class, new()
```
指定したキーからT型のクラスを取得します。
値が取得できなかった場合は第二引数(省略不可)の値を取得します。

### HasKey
```cs
public static bool HasKey (string key)
```
セーブデータ内にキーが存在する場合はtrueを返します。
PlayerPrefsのAPIと同じ感覚で使用可能です。

### DeleteKey
```cs
public static void DeleteKey (string key)
```
指定したキーを持つ値を セーブデータから削除します。
PlayerPrefsのAPIと同じ感覚で使用可能です。

### DeleteAll
```cs
public static void DeleteAll ()
```
セーブデータからすべてのキーと値を削除します。
PlayerPrefsのAPIと同じ感覚で使用可能ですが、PlayerPrefsの値の削除は行いません。
`PlayerPrefs.SetString` されるセーブパスワードを初期化するような挙動を取ります。

### Save
```cs
public static void Save ()
```
セーブデータをセーブパスワードに変換し、PlayerPrefsに保存します。
その後、PlayerPrefs.Save ()も呼び出します。
PlayerPrefsのAPIと同じ感覚で使用可能です。

### Load
```cs
public static void Load ()
```
セーブデータを明示的にロードします。
SaveDataの初期化時にも自動的に呼ばれます。

### GetKeys
```cs
public static List<string> GetKeys ()
```
セーブデータに格納されたキーの一覧を取得します。

### GetJson
```cs
public static string GetJson ()
```
セーブデータに格納されたキーと値の一覧をJSONとして取得します。

### GetSavePassword
```cs
public static string GetSavePassword ()
```
セーブデータに格納されたキーと値の一覧をセーブパスワード(復活の呪文)として取得します。

### GetSaveDataName
```cs
public static string GetSaveDataName ()
```

セーブパスワードの保存に用いるPlayerPrefsのキーを取得します。

### GetJsonFilePath
```cs
public static string GetJsonFilePath ()
```

ExportJsonFileで出力されるファイルのパスを取得します。

### GetSavePasswordFilePath
```cs
public static string GetSavePasswordFilePath ()
```

ExportSavePasswordFileで出力されるファイルのパスを取得します。

### ExportJsonFile
```cs
public static void ExportJsonFile ()
```
セーブデータのJSONファイルを出力します。

### ExportSavePasswordFile
```cs
public static void ExportSavePasswordFile ()
```
セーブパスワードを記載したテキストファイルを出力します。

### OverwriteWithJson
```cs
public static bool OverwriteWithJson (string newJson)
public static bool OverwriteWithJson (string newJson, System.Func<bool> verificationFunc)
```
現在のセーブデータを引数のJSONで上書きします。
上書き後に第二引数の関数で検証を行い、trueが返ってきたら検証成功としてセーブデータを上書きします。
第二引数が無い場合はセーブデータの検証は行いません。
上書きに成功したらtrueを返し、上書きや検証に失敗したりセーブデータの初期化が発生したらセーブデータを上書きせずfalseを返します。
検証する場合は以下のように第二引数を設定してください。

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
現在のセーブデータを引数のセーブパスワードで上書きします。
上書き後に第二引数の関数で検証を行い、trueが返ってきたら検証成功としてセーブデータを上書きします。
第二引数が無い場合はセーブデータの検証は行いません。
上書きに成功したらtrueを返し、上書きや検証に失敗したりセーブデータの初期化が発生したらセーブデータを上書きせずfalseを返します。
検証する場合は以下のように第二引数を設定してください。

```cs
string savePassword = "...";
SaveData.OverwriteWithSavePassword (savePassword, delegate {
	return SaveData.GetInt ("IntKey") > 0 && SaveData.GetInt ("IntKey") <= 100;
});
```

## 設定変更
`SaveDataSettings.cs` に以下の設定があります。

- AesKey(暗号化/復号化キー)
- SaveDataName(セーブパスワードの保存に用いるPlayerPrefsのキーとExport○○関数で出力されるファイルの名前(拡張子抜き))
- SaveDataPath(Export○○関数で出力されるファイルのディレクトリのパス)

上記の設定は `Application.identifier` と `Application.persistentDataPath` を参照して自動的に決定されます。
セキュリティ上の懸念などの理由により設定を変更したい場合はこのファイルを書き換えてください。

## AESの設定とセーブパスワードについて
セーブデータが全く同じであっても、セーブパスワードの文字列は毎回異なります。
これはAESでの暗号化時にIV(初期ベクトル)をランダム生成しているためです。
IVを固定値にすればセーブデータが同じならセーブパスワードも毎回同じになりますが、セキュリティ上の懸念があるのでランダム生成しています。

## サンプル
`Sample/Sample.unity` で動作確認を行えます。
動作確認には `Unity UI` のパッケージが必要です。
ボタンUIを押すことで各種APIの挙動を確認可能です。
