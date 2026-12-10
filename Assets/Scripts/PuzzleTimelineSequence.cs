using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Playables;
using UnityEngine.UI;

/// <summary>
/// Chains the gameplay puzzle timelines:
///   Puzzle_1 plays on its own.
///   Button_1 -> Puzzle_2 (only after Puzzle_1 finishes)
///   Button_2 -> Puzzle_3 (only after Puzzle_2 finishes)
///   Button_3 -> Puzzle_4 (only after Puzzle_3 finishes)
///
/// Every puzzle after the first is held on its last frame so the resulting
/// poses persist. When the next puzzle starts, the previous director is
/// stopped and every pose it drove that the next timeline does not drive is
/// restored, so already-solved objects keep their result.
/// </summary>
[DisallowMultipleComponent]
public class PuzzleTimelineSequence : MonoBehaviour
{
    [SerializeField] private PlayableDirector[] puzzles;
    [SerializeField] private Button[] buttons;

    private bool[] started;
    private bool[] finished;
    private Transform[][] boundTransforms;
    private Dictionary<Transform, PoseData>[] finalPoses;

    private UnityAction[] buttonHandlers;
    private Action<PlayableDirector>[] stoppedHandlers;

    private struct PoseData
    {
        public Vector3 position;
        public Quaternion rotation;
        public Vector3 scale;
    }

    private void Awake()
    {
        ResolveReferences();

        int count = puzzles != null ? puzzles.Length : 0;
        started = new bool[count];
        finished = new bool[count];
        boundTransforms = new Transform[count][];
        finalPoses = new Dictionary<Transform, PoseData>[count];
        stoppedHandlers = new Action<PlayableDirector>[count];

        for (int i = 0; i < count; i++)
        {
            int index = i;
            finalPoses[i] = new Dictionary<Transform, PoseData>();
            boundTransforms[i] = CollectBoundTransforms(puzzles[i]);

            if (puzzles[i] == null)
                continue;

            stoppedHandlers[i] = _ => OnDirectorStopped(index);
            puzzles[i].stopped += stoppedHandlers[i];

            if (i == 0)
            {
                // The first puzzle plays automatically; it must stop at the end
                // so its completion can be observed.
                puzzles[i].extrapolationMode = DirectorWrapMode.None;
                puzzles[i].playOnAwake = true;
                started[i] = true;
            }
            else
            {
                // Keep the final pose instead of reverting the bound Transforms.
                puzzles[i].extrapolationMode = DirectorWrapMode.Hold;
                puzzles[i].playOnAwake = false;
            }
        }

        if (buttons != null)
        {
            buttonHandlers = new UnityAction[buttons.Length];

            for (int i = 0; i < buttons.Length; i++)
            {
                int puzzleIndex = i + 1;
                buttonHandlers[i] = () => PlayPuzzle(puzzleIndex);

                if (buttons[i] == null)
                    continue;

                buttons[i].onClick.AddListener(buttonHandlers[i]);
                buttons[i].interactable = false;
            }
        }
    }

    private void OnDestroy()
    {
        if (buttons != null && buttonHandlers != null)
        {
            for (int i = 0; i < buttons.Length && i < buttonHandlers.Length; i++)
            {
                if (buttons[i] != null && buttonHandlers[i] != null)
                    buttons[i].onClick.RemoveListener(buttonHandlers[i]);
            }
        }

        if (puzzles != null && stoppedHandlers != null)
        {
            for (int i = 0; i < puzzles.Length && i < stoppedHandlers.Length; i++)
            {
                if (puzzles[i] != null && stoppedHandlers[i] != null)
                    puzzles[i].stopped -= stoppedHandlers[i];
            }
        }
    }

    private void Update()
    {
        if (puzzles == null)
            return;

        for (int i = 0; i < puzzles.Length; i++)
        {
            if (!started[i] || finished[i] || puzzles[i] == null)
                continue;

            // Hold mode never raises "stopped"; detect the held last frame.
            PlayableDirector director = puzzles[i];
            if (director.duration > 0.001f &&
                director.time >= director.duration - 0.001f)
            {
                MarkFinished(i);
            }
        }
    }

    private void OnDirectorStopped(int index)
    {
        MarkFinished(index);
    }

    private void MarkFinished(int index)
    {
        if (index < 0 || index >= finished.Length || finished[index])
            return;

        finished[index] = true;
        CapturePoses(index);

        // The button that starts the following puzzle becomes available now.
        if (buttons != null && index < buttons.Length && buttons[index] != null)
            buttons[index].interactable = true;
    }

    private void PlayPuzzle(int index)
    {
        if (puzzles == null || index <= 0 || index >= puzzles.Length)
            return;

        if (puzzles[index] == null || started[index])
            return;

        // The previous timeline must be finished before this one can start.
        if (!finished[index - 1])
            return;

        started[index] = true;

        if (buttons != null && index - 1 < buttons.Length && buttons[index - 1] != null)
            buttons[index - 1].interactable = false;

        ReleasePrevious(index);

        PlayableDirector director = puzzles[index];
        director.extrapolationMode = DirectorWrapMode.Hold;
        director.time = 0;
        director.Play();
        director.Evaluate();
    }

    /// <summary>
    /// Stops the timeline that led into <paramref name="next"/> and restores the
    /// held pose of any object the previous timeline drove but the next one
    /// does not, so shared objects are handed over without losing prior results.
    /// </summary>
    private void ReleasePrevious(int next)
    {
        int prev = next - 1;
        if (prev < 0 || puzzles == null || prev >= puzzles.Length)
            return;

        PlayableDirector previous = puzzles[prev];
        if (previous != null && previous.state == PlayState.Playing)
            previous.Stop();

        var nextBounds = new HashSet<Transform>();
        if (boundTransforms[next] != null)
        {
            foreach (Transform t in boundTransforms[next])
            {
                if (t != null)
                    nextBounds.Add(t);
            }
        }

        Dictionary<Transform, PoseData> poses = finalPoses[prev];
        if (poses == null)
            return;

        foreach (KeyValuePair<Transform, PoseData> pair in poses)
        {
            Transform t = pair.Key;
            if (t == null || nextBounds.Contains(t))
                continue;

            t.localPosition = pair.Value.position;
            t.localRotation = pair.Value.rotation;
            t.localScale = pair.Value.scale;
        }
    }

    private void CapturePoses(int index)
    {
        if (index < 0 || index >= finalPoses.Length || boundTransforms[index] == null)
            return;

        Dictionary<Transform, PoseData> poses = finalPoses[index];
        poses.Clear();

        foreach (Transform t in boundTransforms[index])
        {
            if (t == null)
                continue;

            poses[t] = new PoseData
            {
                position = t.localPosition,
                rotation = t.localRotation,
                scale = t.localScale
            };
        }
    }

    private static Transform[] CollectBoundTransforms(PlayableDirector director)
    {
        if (director == null || director.playableAsset == null)
            return new Transform[0];

        var transforms = new List<Transform>();

        foreach (PlayableBinding output in director.playableAsset.outputs)
        {
            UnityEngine.Object bound = director.GetGenericBinding(output.sourceObject);
            if (bound == null)
                continue;

            var component = bound as Component;
            if (component != null)
            {
                if (!transforms.Contains(component.transform))
                    transforms.Add(component.transform);
                continue;
            }

            var gameObject = bound as GameObject;
            if (gameObject != null && !transforms.Contains(gameObject.transform))
                transforms.Add(gameObject.transform);
        }

        return transforms.ToArray();
    }

    private void ResolveReferences()
    {
        var resolvedPuzzles = new PlayableDirector[4];
        for (int i = 0; i < resolvedPuzzles.Length; i++)
        {
            if (puzzles != null && i < puzzles.Length && puzzles[i] != null)
            {
                resolvedPuzzles[i] = puzzles[i];
                continue;
            }

            GameObject go = GameObject.Find("Timeline_" + (i + 1));
            resolvedPuzzles[i] = go != null ? go.GetComponent<PlayableDirector>() : null;
        }
        puzzles = resolvedPuzzles;

        var resolvedButtons = new Button[3];
        for (int i = 0; i < resolvedButtons.Length; i++)
        {
            if (buttons != null && i < buttons.Length && buttons[i] != null)
            {
                resolvedButtons[i] = buttons[i];
                continue;
            }

            GameObject go = GameObject.Find("Button_" + (i + 1));
            resolvedButtons[i] = go != null ? go.GetComponent<Button>() : null;
        }
        buttons = resolvedButtons;
    }
}
