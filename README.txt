Avatar Auto Hide

English / 日本語（日本語の説明は後半にあります）

English

Automatically hide objects by name in the Scene view when you add an avatar. Objects stay active and VRChat uploads are unaffected.

Before you start

Save your work and try this on a copy of your project. These steps use Unity 2022.3.22f1.

Requires VRChat SDK - Avatars.

If you already use a standalone AvatarAutoHide.cs, save your settings outside the project and remove that script before importing.

Install

1. Extract the ZIP. Open your project in Unity and exit Play Mode.

2. Choose Assets > Import Package > Custom Package… and select the .unitypackage file in the extracted folder.

3. Leave everything checked, click Import and wait for Unity to finish compiling.

Choose what to hide

1. Open Assets/Faey/AvatarAutoHide/Editor/AvatarAutoHide.cs. In NamesToHide, keep only the names you want to hide. Enter one name per line in straight double quotes followed by a comma. Matches ignore capitalization.

2. Set MaxDepth to 0 for direct children, 1 to include grandchildren or -1 for all levels. HideChildren also hides descendants of matching objects. Save and wait for Unity to compile.

Apply and check

In Edit Mode, exit Prefab Mode and drag an avatar prefab with a VRC Avatar Descriptor on its root into the Hierarchy. The script runs automatically on newly added avatars. Existing instances are unchanged. Use the eye icon to show an object again.

Help and removal

If nothing hides, check Scene Visibility, the full object names and MaxDepth. To uninstall, delete Assets/Faey/AvatarAutoHide and restore visibility with the eye icons.


日本語

アバターを配置したとき、指定した名前のオブジェクトをシーンビューで自動的に非表示にします。オブジェクトは有効なままで、VRChat へのアップロードには影響しません。

準備

作業内容を保存し、プロジェクトのコピーでお試しください。ここでは Unity 2022.3.22f1 を使います。

VRChat SDK - Avatars が必要です。

単体の AvatarAutoHide.cs を使用中の場合は、設定をプロジェクトの外に控え、古いスクリプトを削除してからインポートします。

インストール

1. ZIP を展開し、Unity でプロジェクトを開きます。再生中なら停止します。

2. Assets > Import Package > Custom Package… から、展開したフォルダー内の .unitypackage ファイルを選びます。

3. すべてにチェックを入れたまま「Import」を押し、コンパイルが終わるまで待ちます。

非表示にする対象を指定する

1. Assets/Faey/AvatarAutoHide/Editor/AvatarAutoHide.cs を開きます。NamesToHide には非表示にしたいオブジェクトの名前だけを指定します。1 行に 1 つずつ半角の二重引用符で囲み、末尾に半角のカンマを付けます。英字の大文字と小文字は区別しません。

2. MaxDepth はアバター直下のみなら 0、孫までなら 1、全階層なら -1 に設定します。HideChildren が有効な場合、一致したオブジェクトの子孫も非表示になります。保存してコンパイルの完了を待ちます。

動作を確認する

プレハブモードを終了し、編集モードでルートに VRC Avatar Descriptor が付いたアバターのプレハブを Hierarchy にドラッグします。新しく配置したアバターに自動で適用されます。配置済みのアバターには影響しません。再表示するには目のアイコンをクリックします。

困ったとき・アンインストール

非表示にならない場合は Scene Visibility、オブジェクト名、MaxDepth を確認します。アンインストール時は Assets/Faey/AvatarAutoHide を削除し、目のアイコンで表示を戻します。
