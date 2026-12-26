# Unity VR Training Toolkit

A Unity 6.3 package for short, interactive lessons. The Sorting Station sample runs on a world-space canvas. Learners select shapes and answer two questions in English or Hindi. The runtime can also receive events from XR objects.

## Try the sample

1. Extract the ZIP outside Assets. Keep the folder in place while using it as a local package.
2. In Unity 6.3 open Window → Package Management → Package Manager. Choose + → Install package from disk and select package.json.
3. Select Unity VR Training Toolkit, expand Samples and import Sorting Station.
4. Open SortingStation.unity under Assets/Samples. Press Play with a landscape Game view. The camera and panel appear at runtime.
5. Click Next, select the blue square and click Next. Choose Triangle, then Next. Select the orange circle, then Next. Choose Four and Finish. Expect 2/2.
6. Switch language halfway through. Try an incorrect choice before correcting it. Expect 1/2 if one question was missed on the first attempt. Previous preserves scores and Restart clears them.

## Build a lesson

Add TrainingManager to a scene object and drag a JSON TextAsset into Lesson. A minimal lesson looks like this.

```json
{"steps":[
  {"en":"Select the box.","hi":"डिब्बा चुनें।","target":"box"},
  {"en":"Which object did you select?","hi":"आपने क्या चुना?","answers":["Box","Ball"],"answersHi":["डिब्बा","गेंद"],"correctOneBased":1}
]}
```

Both prompt translations are required. Omit target and answers for an information step. Targets are case sensitive. Quiz keys start at one in JSON. The Answer method takes a zero-based index. A wrong answer requires a retry and earns no points for that question. Object selection gates progress without affecting the score.

Use the Gonekar.Training namespace and reference Training.Runtime from your assembly definition. Subscribe to changed before Start to display Prompt, Choices and State.Ready. Use Next, Previous, ToggleLanguage and Restart for controls. Read State.Score and State.Total on completed. Progress lives in memory.

## XR setup

The package does not configure a headset. In an XR project with a working XR Origin, tag the headset camera MainCamera. Add an EventSystem with an XR UI Input Module and enable UI interaction on the ray interactor. The sample looks for the XR Interaction Toolkit Tracked Device Graphic Raycaster at runtime. Verify it appears on Sorting Panel in Play Mode. If assembly stripping removes it, reference that component directly in the imported sample. For physical props, add TrainingTarget to a selectable object, assign Manager and Target Id and connect Select Entered to TrainingTarget.Activate. Test on your target device.

## Sample limits

The sample layout expects the supplied five steps, two shape IDs and three choices per quiz. It uses pre-rendered Hindi labels for consistent shaping. For text edits on Windows run Tests~/RenderLabels.ps1 from the repository root with Nirmala UI installed, then reimport the sample. For arbitrary lessons, use a custom view with a Devanagari-capable font and shaping support. The runtime exposes both languages directly from JSON.

## Verification and contributions

Run `dotnet run --project Tests~/Checks.csproj` with a .NET 10 compatible SDK. This checks the session logic outside Unity. It does not test Unity serialization, rendering or XR. Please include Unity version, input configuration, steps to reproduce and expected results when reporting bugs. Keep client code and assets out of pull requests.

## Publishing

Copy the extracted files into the existing repository root alongside LICENSE and .gitignore. Review README.md before replacing it. Keep all .meta files and folder names including the trailing ~. Exclude generated bin and obj folders. Test the imported sample before publishing a release.

MIT license. See LICENSE in the repository.

