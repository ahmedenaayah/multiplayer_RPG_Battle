using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Ares.Examples.GameManager;
using static Gestures;


/// <summary>Represents a collection of gesture recognition methods.</summary>
/// <remarks>This class is used to recognize and respond to various user gestures, such as taps, swipes, and pinches.</remarks>
public class Gestures : MonoBehaviour
{
    public GesturesHandler gesturesHandler;
    [SerializeField] private GestureAsset regularAttackGestureAsset;
    [SerializeField] private GestureAsset healGestureAsset;
    [SerializeField] private GestureAsset defendGestureAsset;
    [SerializeField] private GestureAsset energyShieldGestureAsset;
    [SerializeField] private GestureAsset specialAttackGestureAsset;

    /// <summary>Represents the types of gestures that can be recognized.</summary>
    public enum GestureType
    {
        regularAttack, SpecialAttack, Defend, Shield, Item, Heal, SwapHero, None
    }
    public Dictionary<GestureType, GesturesReference> gesture;
    public Dictionary<GestureType, GestureAsset> gestureAsset;


    [System.Serializable]
    /// <summary>Represents a gesture asset.</summary>
    /// <remarks>A gesture asset is a collection of gesture data that can be used to recognize a specific gesture.</remarks>
    public class GestureAsset
    {
        public GameObject gesturePrefab;
        public LineRenderer gestureLineRenderer;
        public ActorHighlighter.HighlightType activeTargetsHighLight;
        public ActorHighlighter.HighlightType selectTargetsHighLight;
        public Color gestureInitialColor;
        public Color gestureEndColor;

    }
    /// <summary>Represents a collection of gesture definitions.</summary>
    public class GesturesReference
    {
        public GameObject gesture;
        public LineRenderer gestureLineRenderer;

        public GameObject[] twoFingerGesture;
        public LineRenderer[] twoFingerGestureLineRenderer;

        public CollisionDetector collisionDetector;

        /// <summary>Creates a new instance of the GesturesReference class.</summary>
        /// <param name="gesture">The GameObject representing the gesture.</param>
        /// <param name="gestureLineRenderer">The LineRenderer used to render the gesture.</param>
        public GesturesReference(GameObject gesture, LineRenderer gestureLineRenderer)
        {
            this.gesture = gesture;
            this.gestureLineRenderer = gestureLineRenderer;
        }
        /// <summary>Creates a new instance of the GesturesReference class.</summary>
        /// <param name="gesture">An array of GameObjects representing the two-finger gesture.</param>
        /// <param name="gestureLineRenderer">An array of LineRenderers representing the two-finger gesture.</param>
        /// <param name="collisionDetector">The CollisionDetector used to detect collisions between the gesture and other objects.</param>
        public GesturesReference(GameObject[] gesture, LineRenderer[] gestureLineRenderer, CollisionDetector collisionDetector)
        {
            this.twoFingerGesture = gesture;
            this.twoFingerGestureLineRenderer = gestureLineRenderer;
            this.collisionDetector = collisionDetector;
        }
    }
    /// <summary>Initializes the gesture assets and references for the game.</summary>
    /// <remarks>
    /// This method initializes the gesture assets and references for the game. It creates a dictionary of gesture assets and a dictionary of gesture references.
    /// The gesture assets are used to store the prefabs and line renderers for each gesture type, while the gesture references are used to store the instantiated game objects for each gesture type.
    /// </remarks>
    private void Awake()
    {
        gestureAsset = new Dictionary<GestureType, GestureAsset>(5);

        gestureAsset.Add(GestureType.regularAttack, regularAttackGestureAsset);
        gestureAsset.Add(GestureType.Heal, healGestureAsset);
        gestureAsset.Add(GestureType.Defend, defendGestureAsset);
        gestureAsset.Add(GestureType.Shield, energyShieldGestureAsset);
        gestureAsset.Add(GestureType.SpecialAttack, specialAttackGestureAsset);
        gestureAsset.Add(GestureType.None, null);


        gesture = new Dictionary<GestureType, GesturesReference>(6);

        var gestureRef = Instantiate(regularAttackGestureAsset.gesturePrefab);
        var lineRef = Instantiate(regularAttackGestureAsset.gestureLineRenderer);

        var collisionDetector = gestureRef.GetComponent<CollisionDetector>();
        collisionDetector.gestures = this;
        collisionDetector.gesturesHandler = gesturesHandler;

        var GestureReference = new GesturesReference(gestureRef, lineRef);
        gesture.Add(GestureType.regularAttack, GestureReference);

        GestureReference = new GesturesReference(gestureRef, lineRef);
        gesture.Add(GestureType.Defend, GestureReference);


        var twoFingerGestureRef = new GameObject[3];
        var twoFingerlineRef = new LineRenderer[3];

        for (int i = 0; i < 3; i++)
        {
            twoFingerGestureRef[i] = Instantiate(specialAttackGestureAsset.gesturePrefab);
            twoFingerlineRef[i] = Instantiate(specialAttackGestureAsset.gestureLineRenderer);

            var colorGesture = specialAttackGestureAsset.gestureInitialColor;
            twoFingerlineRef[i].startColor = colorGesture;
            twoFingerlineRef[i].endColor = colorGesture;

            if (i != 0)
            {
                Destroy(twoFingerGestureRef[i].GetComponent<CollisionDetector>());
            }
        }

        collisionDetector = twoFingerGestureRef[0].GetComponent<CollisionDetector>();
        collisionDetector.gestures = this;
        collisionDetector.gesturesHandler = gesturesHandler;
        collisionDetector.enabled = false;

        collisionDetector.enableCollision = false;

        GestureReference = new GesturesReference(twoFingerGestureRef, twoFingerlineRef, collisionDetector);
        gesture.Add(GestureType.SpecialAttack, GestureReference);

        gestureRef = Instantiate(healGestureAsset.gesturePrefab);
        // lineRef = Instantiate(healGestureAsset.gestureLineRenderer);
        collisionDetector = gestureRef.GetComponent<CollisionDetector>();
        collisionDetector.gestures = this;
        collisionDetector.gesturesHandler = gesturesHandler;

        GestureReference = new GesturesReference(gestureRef, null);
        gesture.Add(GestureType.Heal, GestureReference);


        twoFingerGestureRef = new GameObject[2];
        twoFingerlineRef = new LineRenderer[2];

        for (int i = 0; i < 2; i++)
        {
            twoFingerGestureRef[i] = Instantiate(energyShieldGestureAsset.gesturePrefab);
            twoFingerlineRef[i] = Instantiate(energyShieldGestureAsset.gestureLineRenderer);

            var colorGesture = energyShieldGestureAsset.gestureInitialColor;
            twoFingerlineRef[i].startColor = colorGesture;
            twoFingerlineRef[i].endColor = colorGesture;
        }



        GestureReference = new GesturesReference(twoFingerGestureRef, twoFingerlineRef, null);
        gesture.Add(GestureType.Shield, GestureReference);

        SetOffGestures();

    }
    /// <summary>Disables all gestures.</summary>
    /// <remarks>
    /// This method disables all gestures by setting their corresponding game objects and line renderers to inactive.
    /// </remarks>
    public void SetOffGestures()
    {
        gesture[GestureType.regularAttack].gesture.SetActive(false);
        gesture[GestureType.regularAttack].gestureLineRenderer.gameObject.SetActive(false);

        for (int i = 0; i < 3; i++)
        {
            gesture[GestureType.SpecialAttack].twoFingerGesture[i].SetActive(false);
            gesture[GestureType.SpecialAttack].twoFingerGestureLineRenderer[i].gameObject.SetActive(false);

            gesture[GestureType.SpecialAttack].collisionDetector.enableCollision = false;

        }
        for (int i = 0; i < 2; i++)
        {
            gesture[GestureType.Shield].twoFingerGesture[i].SetActive(false);
            gesture[GestureType.Shield].twoFingerGestureLineRenderer[i].gameObject.SetActive(false);
        }
        gesture[GestureType.Heal].gesture.SetActive(false);
        if (gesture[GestureType.Heal].gestureLineRenderer)
        {
            gesture[GestureType.Heal].gestureLineRenderer.gameObject.SetActive(false);
        }

    }
    /// <summary>Enables a gesture and sets its position.</summary>
    /// <param name="gestureType">The type of gesture to enable.</param>
    /// <param name="actorPosition">The position of the actor.</param>
    /// <returns>A reference to the enabled gesture.</returns>
    public GesturesReference EnableGesture(GestureType gestureType, Transform actorPosition)
    {

        SetOffGestures();

        if (gesture[gestureType].gestureLineRenderer)
        {
            gesture[gestureType].gestureLineRenderer.SetPosition(0, actorPosition.position);
            gesture[gestureType].gestureLineRenderer.SetPosition(1, actorPosition.position);
            gesture[gestureType].gestureLineRenderer.gameObject.SetActive(true);
        }
        gesture[gestureType].gesture.transform.position = actorPosition.position;
        gesture[gestureType].gesture.SetActive(true);
        return gesture[gestureType];
    }
    /// <summary>Enables a special attack gesture.</summary>
    /// <param name="gestureType">The type of gesture to enable.</param>
    /// <param name="actorPosition">The position of the actor performing the gesture.</param>
    /// <param name="targetCount">The number of targets for the gesture.</param>
    /// <param name="enableSelectingTarget">Whether or not to enable selecting a target.</param>
    /// <returns>A GesturesReference object representing the enabled gesture.</returns>
    public GesturesReference EnableSpecialAttackGesture(GestureType gestureType, Transform actorPosition, int targetCount, bool enableSelectingTarget)
    {

        SetOffGestures();
        for (int i = 0; i < targetCount; i++)
        {
            if (gesture[gestureType].twoFingerGestureLineRenderer[i])
            {
                gesture[gestureType].twoFingerGestureLineRenderer[i].SetPosition(0, actorPosition.position);
                gesture[gestureType].twoFingerGestureLineRenderer[i].SetPosition(1, actorPosition.position);

                if (i == 1)
                {
                    var linePos = gesture[gestureType].twoFingerGestureLineRenderer[i].GetPosition(1);
                    linePos.y -= 3f;
                    gesture[gestureType].twoFingerGestureLineRenderer[i].SetPosition(1, linePos);

                }
                else if (i == 2)
                {
                    var linePos = gesture[gestureType].twoFingerGestureLineRenderer[i].GetPosition(1);
                    linePos.y += 3f;
                    gesture[gestureType].twoFingerGestureLineRenderer[i].SetPosition(1, linePos);
                }

                gesture[gestureType].twoFingerGestureLineRenderer[i].gameObject.SetActive(true);
            }

            gesture[gestureType].twoFingerGesture[i].transform.position = actorPosition.position;
            gesture[gestureType].twoFingerGesture[i].SetActive(true);

            gesture[gestureType].collisionDetector.enableCollision = enableSelectingTarget;
        }
        return gesture[gestureType];
    }
    /// <summary>Enables the energy shield gesture.</summary>
    /// <param name="gestureType">The type of gesture to enable.</param>
    /// <param name="actorPosition">The position of the actor.</param>
    /// <returns>A GesturesReference object representing the enabled gesture.</returns>
    /// <remarks>
    /// This method sets off all other gestures and enables the specified gesture. It also sets the position of the gesture
    /// and its line renderer to the actor's position. If the gesture is a two-finger gesture, it also adjusts the line renderer's
    /// position to be slightly below the actor's position.
    /// </remarks>
    public GesturesReference EnableEnergyShieldGesture(GestureType gestureType, Transform actorPosition)
    {

        SetOffGestures();
        for (int i = 0; i < 2; i++)
        {
            if (gesture[gestureType].twoFingerGestureLineRenderer[i])
            {
                gesture[gestureType].twoFingerGestureLineRenderer[i].SetPosition(0, actorPosition.position);

                if (i == 0)
                {
                    var linePos = gesture[gestureType].twoFingerGestureLineRenderer[i].GetPosition(0);
                    linePos.y -= 3.5f;
                    gesture[gestureType].twoFingerGestureLineRenderer[i].SetPosition(0, linePos);
                }
                gesture[gestureType].twoFingerGestureLineRenderer[i].SetPosition(1, actorPosition.position);

                gesture[gestureType].twoFingerGestureLineRenderer[i].gameObject.SetActive(true);
            }

            gesture[gestureType].twoFingerGesture[i].transform.position = actorPosition.position;
            gesture[gestureType].twoFingerGesture[i].SetActive(true);
        }
        return gesture[gestureType];
    }
}
