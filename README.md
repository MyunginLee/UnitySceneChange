# IMDM Course Material


This Unity tutorial shows how to change scenes using a trigger.


Second scene shows cloning gameobject and make them chase a certain target.

![image](https://github.com/user-attachments/assets/0e29f39f-9dd2-4e1b-8998-dfd0ff4a71c2)

## Camera afterimage

`03_UnityPlayerController` has **EDM Afterimage** on its **Main Camera**. Enter Play mode and move the player to see bright parts of the previous frames fade into trails.

To use it in another scene in this Built-in Render Pipeline project, select the camera and choose **Add Component → Rendering → EDM Afterimage**. **Trail Seconds** defaults to `0.35`. Increase it for longer trails or uncheck the component to turn the effect off. To use the effect in another Built-in project, copy the `Assets/CameraEffects` folder with its bundled shader.
