# Avatar Auto Hide

This standalone Unity Editor tool hides selected objects in the Scene view when you add a VRChat avatar. The objects stay active. No other Faey tools are required.

## Install from source

Copy [Assets/Faey/AvatarAutoHide](Assets/Faey/AvatarAutoHide) and its sibling `.meta` file into `Assets/Faey/` in a Unity project with the VRChat Avatars SDK. Remove any older standalone copy first. See the [user guide](README.txt) for name matching, search depth, and installer instructions.

## Development and verification

The source project uses Unity 2022.3.22f1. The [editor script](Assets/Faey/AvatarAutoHide/Editor/AvatarAutoHide.cs) compiles without the SDK and starts listening for avatars when the descriptor type is available.

Run the [verification script](Verification/Assets/Editor/VerifyAutoHide.cs) in a disposable VRChat Avatars project. It writes `Assets/Test.prefab` and exits Unity.

1. Install the source in the disposable project and copy the verification script into its `Assets/Editor/` folder.
2. Close that project and launch Unity with `-batchmode -projectPath "<disposable project path>" -executeMethod VerifyAutoHide.Run -logFile "<log path>"`. Omit `-quit` so the editor update checks can finish.
3. Check for exit code 0 and `PASS AutoHide` in the log.

## License

Avatar Auto Hide is available under the [MIT License](LICENSE). Copyright © 2026 Faey.
