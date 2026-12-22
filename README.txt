# Avatar Auto Hide 1.0.0 by Faey

Automatically hides SPS and Manuka_underwear_stocking in Unity's Scene view
when you drop a new avatar into the Hierarchy. It uses the eye icon, so
your objects stay active and your VRChat upload looks the same.

## Install

1. Open your VRChat Avatars project in Unity.
2. Drag AvatarAutoHide-1.0.0.unitypackage into the Project window.
3. Click Import and wait for Unity to finish compiling.
4. Drag an avatar prefab into the Hierarchy. Its root needs a VRC Avatar
   Descriptor. There's nothing to attach or turn on.

Already using the old standalone AvatarAutoHide.cs? Save your custom names
and remove the old script before importing so only one copy runs.

## Change what gets hidden

Open Assets/Faey/AvatarAutoHide/Editor/AvatarAutoHide.cs.
Under NamesToHide, add one name per line inside the braces, like this:

    "SPS",
    "Manuka_underwear_stocking",
    "MyAccessory",

MaxDepth starts at 0 for direct children. Use 1 to include grandchildren,
2 for one more level, or -1 to search all levels.

Names match in full and ignore capitalization. Set PartialMatch to true
to match part of a name, such as "Manuka_underwear". HideChildren also
hides everything under a match, even beyond MaxDepth.

Save the script and wait for Unity to compile. Try a fresh avatar drop.
Existing avatars stay as they are. Duplicating an avatar also creates a
new instance. Click the eye to show an object again whenever you like.

If nothing hides, check the names, MaxDepth, and the Scene Visibility
toggle in the Scene view. Use Edit Mode outside Prefab Mode.

To uninstall, delete Assets/Faey/AvatarAutoHide. Use the eye icons to
show any objects you previously hid.

## License

Copyright (c) 2026 Faey. MIT License.
https://github.com/faey69/AvatarAutoHide/blob/main/LICENSE
