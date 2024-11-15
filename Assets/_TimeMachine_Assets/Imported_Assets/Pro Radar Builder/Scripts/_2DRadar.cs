using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DaiMangou.ProRadarBuilder.Editor;
using UnityEngine;
using UnityEngine.Rendering;

namespace DaiMangou.ProRadarBuilder
{
    [AddComponentMenu("Tools/DaiMangou/2D Radar")]

    public class _2DRadar : MonoBehaviour
    {
        public delegate void DoInstanceObjectCheck();

        /// <summary>
        ///     trigger search for new objes for the radar to track as blips
        /// </summary>
        public static DoInstanceObjectCheck doInstanceObjectCheck;


        [SerializeField] private GameObject followDescriptionPopup;
        [SerializeField] private GameObject followDescriptionPopupEffect_Parent;

        private float originalXPading;
        private float originalYPading;
        private float originalDiameter;

        /// <summary>
        ///     when set to true, will trigger a search for objects to track, once completed , it will reset it false
        /// </summary>
        internal bool BeginObjectInstanceCheck = true;

        public void OnEnable()
        {
            // subscrive to the event
            doInstanceObjectCheck += InstanceObjectCheck;
        }

        public void OnDisable()
        {
            // unsubscribe from the evnet
            doInstanceObjectCheck -= InstanceObjectCheck;
        }

        public void Start()
        {
            followDescriptionPopup.SetActive(false);
            InstanceObjectCheck();
            ReadyCheck();
            SetBlipParentObject();
        }

        public void HighlightRadar()
        {
            originalXPading = RadarDesign.xPadding; 
            originalYPading = RadarDesign.yPadding;  
            originalDiameter = RadarDesign.RadarDiameter;

            followDescriptionPopup.SetActive(true);
            followDescriptionPopupEffect_Parent.transform.localScale = new Vector3(0, 1, 1);

            StartCoroutine(RadarHighlightEffect());
        }

        private IEnumerator RadarHighlightEffect()
        {
            /*
            // Move the radar object close to the camera's center (slightly forward in Z)
            Vector3 highlightPosition = Camera.main.transform.position + Camera.main.transform.forward * 2.0f;

            // Scale up the radar object slightly for the highlight effect
            transform.position = highlightPosition;
            transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);

            // Start a pulsing scale effect on the popup parent
            iTween.ScaleTo(followDescriptionPopupEffect_Parent, iTween.Hash(
                "scale", Vector3.one * 1.07f,
                "time", 0.5f,
                "easeType", iTween.EaseType.easeInOutSine,
                "loopType", iTween.LoopType.pingPong
            ));

            yield return new WaitForSeconds(1.5f); // Wait for highlight animation

            // Animate radar back to its original position and scale
            iTween.MoveTo(gameObject, iTween.Hash(
                "position", radarPosition,
                "time", 1f,
                "easetype", iTween.EaseType.easeInOutQuad
            ));

            iTween.ScaleTo(gameObject, iTween.Hash(
                "scale", radarScale,
                "time", 1f,
                "easetype", iTween.EaseType.easeInOutQuad
            ));

            yield return new WaitForSeconds(1.1f); // Wait for animations to complete

            radarStop = false;
            iTween.Stop(followDescriptionPopupEffect_Parent);
            followDescriptionPopup.SetActive(false);

            */

           // AnimateRadar(true);

            yield return new WaitForSeconds(0.5f);

            iTween.ScaleTo(followDescriptionPopupEffect_Parent, iTween.Hash(
                "x", 1,
                "time", 0.3f
                ));

            yield return new WaitForSeconds(2);

            iTween.ScaleTo(followDescriptionPopupEffect_Parent, iTween.Hash(
                "x", 0,
                "time", 0.3f
                ));

            yield return new WaitForSeconds(0.3f);

          //  AnimateRadar(false);
        }

        void AnimateRadar(bool status)
        {
            var screenWidth = Screen.width;
            var screenheight = Screen.height;

            print("screen width is " + screenWidth);
            print("screem height is " + screenheight);

            iTween.ValueTo(gameObject, iTween.Hash(
                "from",  status ? originalDiameter : 1.3f,
                "to", status ?  1.3f : originalDiameter,
                "time", 0.5f,
                "onupdate", "OnUpdateScale",
                "onupdatetarget", gameObject,
                "easetype", iTween.EaseType.linear
            ));

            iTween.ValueTo(gameObject, iTween.Hash(
                "from", status ? new Vector3(originalXPading, originalYPading, 0) : new Vector3(-(screenWidth / 2), (screenheight / 2), 0),
                "to", status ? new Vector3(-(screenWidth / 2), (screenheight / 2), 0) : new Vector3(originalXPading, originalYPading, 0),
                "time", 0.5f,
                "onupdate", "OnUpdatePosition",
                "onupdatetarget", gameObject,
                "easetype", iTween.EaseType.linear
            ));
        }

        void OnUpdateScale(float value)
        {
            RadarDesign.RadarDiameter = value;
        }

        void OnUpdatePosition(Vector3 value)
        {
            RadarDesign.xPadding = value.x;
            RadarDesign.yPadding = value.y;
        }

        /// <summary>
        ///     will trigger a search for objects to track
        /// </summary>
        private void InstanceObjectCheck()
        {
            BeginObjectInstanceCheck = true;
        }


        public void Update()
        {
            if (Input.GetKeyDown(KeyCode.Z))
            {
                RadarDesign.xPadding = -500;
            }
            else if(Input.GetKeyDown(KeyCode.X))
            {
                RadarDesign.xPadding = 10;
            }
            // set up our  renderingCamera and main Camera
            CameraSetup();
            // Determine the front facing direction of the radar
            Frontis();
            // manage the rotations of the radar itself
            if (!RadarDesign.UseCustomPositioning)
                SetRotations();
            // set the dimentions of the radar 
            SetRadarDimentions();
            // manages the positioning of the radar
            if (!RadarDesign.UseCustomPositioning)
                SnapAndPositioning();
            //manage the poition, rotation and scale of the center blip
            CenterObjectBlip();
            // manage the position, rotation and scale for all other blips
            CheckAndSetBlips();
            // manages the Static and Realtime minimap systems
            Minimap();
            // manages specifically target objects rotations
            RotateSpecifics();
        }

        internal void ReadyCheck()
        {
            if (transform.parent)
            {
                Debug.LogWarning("2D Radar des not need to be the child of any object.This may cause unanted effects");
            }
        }

        private void SetBlipParentObject()
        {
            RadarDesign.BlipsParentObject = transform.Find("Blips");

            if (RadarDesign.BlipsParentObject == null)
            {
                Debug.LogWarning("This version of the Radar Builder requires that an object named 'Blips' is made the child of your radar. This is done automatically when you create a new Radar");
                GameObject tempBLipsContiner = new GameObject("Blips");
                tempBLipsContiner.transform.parent = transform;
                tempBLipsContiner.transform.localPosition = Vector3.zero;
                RadarDesign.BlipsParentObject = tempBLipsContiner.transform;
                Debug.Log("Radar Builder has created a Temporary 'Blips' container object, Please create a new gameobject named 'Blips' and make it a child of your Radar gameobject");
            }
        }

        /// <summary>
        ///     here we setup main camera, this script will constantly searn for your main camera or camera you wish to find IF it
        ///     is not yet found
        ///     during th abscence of a camera , no errors will be thrown.
        ///     However you will be warned if you do not set a 'Rendering camera' for your radar.
        /// </summary>
        private void CameraSetup()
        {
            #region Setup the camera

            if (!RadarDesign.camera)
                if (!RadarDesign.ManualCameraSetup)
                    if (RadarDesign.UseMainCamera)
                        RadarDesign.camera = Camera.main;
                    else
                        try
                        {
                            RadarDesign.camera = GameObject.FindWithTag(RadarDesign.CameraTag).GetComponent<Camera>();
                        }
                        catch
                        {
                            return;
                        }
            if (RadarDesign.camera == null)
                return;

            #endregion

            #region Setup RenderCamera

            if (RadarDesign.renderingCamera)
            {
                if (!RadarDesign.UseCustomPositioning)
                    RadarDesign.renderingCamera.transform.rotation = RadarDesign.camera.transform.rotation;
            }
            else
            {
                Debug.LogWarning(
                    "Please specify a rendering camera, Your rendering camera was created when you created this radar ");
                Debug.Break();
            }

            #endregion
        }

        /// <summary>
        ///     Here we determine which direction we wish for our radars front to be
        ///     For example, If you ser Frontis to be East then all blips moving forward through the Z axis will appear to be
        ///     moving to the east in your radar .
        ///     This makes the function very useful for various games
        /// </summary>
        private void Frontis()
        {
            #region Front is 

            switch (RadarDesign.frontIs)
            {
                case FrontIs.North:
                    RadarDesign.RadarRotationOffset = 0;
                    break;
                case FrontIs.East:
                    RadarDesign.RadarRotationOffset = 270;

                    break;
                case FrontIs.South:
                    RadarDesign.RadarRotationOffset = 180;

                    break;
                case FrontIs.West:
                    RadarDesign.RadarRotationOffset = 90;

                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
            RadarDesign.BlipsParentObject.transform.localEulerAngles = new Vector3(RadarDesign.BlipsParentObject.transform.localEulerAngles.x, RadarDesign.BlipsParentObject.transform.localEulerAngles.y, RadarDesign.RadarRotationOffset);
            #endregion
        }

        /// <summary>
        ///     Here we set the rotation of our radar to be proportional to the rotation of the target camera
        /// </summary>
        private void SetRotations()
        {
            #region Set Rotation of radar

            transform.eulerAngles = new Vector3(
                RadarDesign.camera.transform.eulerAngles.x,
                RadarDesign.camera.transform.eulerAngles.y,
             RadarDesign.camera.transform.eulerAngles.y);

            #endregion
        }

        /// <summary>
        ///     Scale the radar lie any other object or by usign the  RadarDiameter Value when UseLocalScale is true
        /// </summary>
        private void SetRadarDimentions()
        {
            #region Setting Radar Dimentions

            transform.localScale = RadarDesign.UseLocalScale
                ? transform.localScale
                : new Vector3(RadarDesign.RadarDiameter, RadarDesign.RadarDiameter, RadarDesign.RadarDiameter);

            #endregion
        }

        /// <summary>
        ///     Snap position allows for the radar to be positioned in 9 points of the screen
        /// </summary>
        private void SnapAndPositioning()
        {
            RadarDesign.SnappedRect.size = new Vector2(DMMath.REQS(Screen.height, DMMath.Mv),
                DMMath.REQS(Screen.height, DMMath.Mv));

            #region Snap&Manual positioning

            // for every increase or decrease of 0.01 in radar diameter above or below 1 will result in  the amount of times * 0.0024096385

            var scale = transform.localScale.x;

            var autoScalingForChangeInDiameter = Mathf.Abs((1 - scale) / 0.01f) * DMMath.ScalingConstant;
            // Do not change this value

            var posOffSetByScale = RadarDesign.IgnoreDiameterScale
                ? 0
                : scale < 1
                    ? Screen.height * autoScalingForChangeInDiameter
                    : scale > 1 ? -(Screen.height * autoScalingForChangeInDiameter) : 0;


            switch (RadarDesign.radarPositioning)
            {
                case RadarPositioning.Manual:
                    RadarDesign.SnappedRect.position = new Vector2(RadarDesign.RadarRect.xMax,
                        -RadarDesign.RadarRect.yMax + Screen.height);

                    transform.position =
                        RadarDesign.renderingCamera.ScreenToWorldPoint(
                            new Vector3(RadarDesign.SnappedRect.center.x + RadarDesign.xPadding,
                                RadarDesign.SnappedRect.center.y - RadarDesign.SnappedRect.height -
                                RadarDesign.yPadding, RadarDesign2D.ConstantRadarRenderDistance));

                    break;
                case RadarPositioning.Snap:
                    switch (RadarDesign.snapPosition)
                    {
                        case SnapPosition.TopLeft:
                            RadarDesign.SnappedRect =
                                ThisScreen.ScreenRect.ToUpperLeft(RadarDesign.SnappedRect.width,
                                        RadarDesign.SnappedRect.width, -posOffSetByScale, posOffSetByScale)
                                    .AddRect(0, Screen.height - RadarDesign.SnappedRect.size.y);
                            break;
                        case SnapPosition.TopRight:
                            RadarDesign.SnappedRect =
                                ThisScreen.ScreenRect.ToUpperRight(RadarDesign.SnappedRect.width,
                                        RadarDesign.SnappedRect.width, posOffSetByScale, posOffSetByScale)
                                    .AddRect(0, Screen.height - RadarDesign.SnappedRect.size.y);
                            break;
                        case SnapPosition.BottomLeft:
                            RadarDesign.SnappedRect =
                                ThisScreen.ScreenRect.ToLowerLeft(RadarDesign.SnappedRect.width,
                                        RadarDesign.SnappedRect.width, -posOffSetByScale, -posOffSetByScale)
                                    .AddRect(0, -Screen.height + RadarDesign.SnappedRect.size.y);
                            break;
                        case SnapPosition.BottomRight:
                            RadarDesign.SnappedRect =
                                ThisScreen.ScreenRect.ToLowerRight(RadarDesign.SnappedRect.width,
                                        RadarDesign.SnappedRect.width, posOffSetByScale, -posOffSetByScale)
                                    .AddRect(0, -Screen.height + RadarDesign.SnappedRect.size.y);
                            break;
                        case SnapPosition.Center:
                            RadarDesign.SnappedRect = ThisScreen.ScreenRect.ToCenter(RadarDesign.SnappedRect.width,
                                RadarDesign.SnappedRect.width);
                            break;
                        case SnapPosition.LeftMiddle:
                            RadarDesign.SnappedRect = ThisScreen.ScreenRect.ToCenterLeft(RadarDesign.SnappedRect.width,
                                RadarDesign.SnappedRect.width, -posOffSetByScale);
                            break;
                        case SnapPosition.RightMiddle:
                            RadarDesign.SnappedRect = ThisScreen.ScreenRect.ToCenterRight(
                                RadarDesign.SnappedRect.width, RadarDesign.SnappedRect.width, posOffSetByScale);
                            break;
                        case SnapPosition.BottomMiddle:
                            RadarDesign.SnappedRect =
                                ThisScreen.ScreenRect.ToCenterBottom(RadarDesign.SnappedRect.width,
                                        RadarDesign.SnappedRect.width, 0, -posOffSetByScale)
                                    .AddRect(0, -Screen.height + RadarDesign.SnappedRect.size.y);
                            break;
                        case SnapPosition.TopMiddle:
                            RadarDesign.SnappedRect =
                                ThisScreen.ScreenRect.ToCenterTop(RadarDesign.SnappedRect.width,
                                        RadarDesign.SnappedRect.width, 0, posOffSetByScale)
                                    .AddRect(0, Screen.height - RadarDesign.SnappedRect.size.y);
                            break;
                        default:
                            throw new ArgumentOutOfRangeException();
                    }
                    transform.localPosition = RadarDesign.renderingCamera.ScreenToWorldPoint(new Vector3(
                        RadarDesign.SnappedRect.center.x + RadarDesign.xPadding,
                        RadarDesign.SnappedRect.center.y - RadarDesign.yPadding,
                        RadarDesign2D.ConstantRadarRenderDistance));


                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            #endregion
        }

        /// <summary>
        ///     Here we create the center blip  by simply checking the blip values which you have set and then instancing a sprite
        ///     to match your settings. it simply remains in the center of your radar
        ///     if you have not set the center object to be 'Acive'  then the radar itself will be the centr object and no blip
        ///     will be shown.
        /// </summary>
        private void CenterObjectBlip()
        {
            #region CenterObject BLip

            if (_RadarCenterObject2D.IsActive)
            {


                if (!_RadarCenterObject2D.Instanced)
                {
                    // if we are creating the center object as a sprite

                    #region Sprite

                    if (_RadarCenterObject2D._CreateBlipAs == CreateBlipAs.AsSprite ||
                        _RadarCenterObject2D._CreateBlipAs == CreateBlipAs.AsMesh)
                    {
                        _RadarCenterObject2D.CenterBlip = new GameObject().transform;
                        _RadarCenterObject2D.CenterBlip.transform.parent = RadarDesign.BlipsParentObject;
                        _RadarCenterObject2D.CenterBlip.name = _RadarCenterObject2D.Tag;
                        _RadarCenterObject2D.CenterBlip.transform.position = transform.position;
                        _RadarCenterObject2D.CenterBlip.localScale = new Vector3(_RadarCenterObject2D.BlipSize,
                            _RadarCenterObject2D.BlipSize, _RadarCenterObject2D.BlipSize);
                        _RadarCenterObject2D.CenterBlip.gameObject.AddComponent<SpriteRenderer>();
                        var centerObjectSpriteRenderer = _RadarCenterObject2D.CenterBlip.GetComponent<SpriteRenderer>();
                        centerObjectSpriteRenderer.material =
                            _RadarCenterObject2D.BlipMaterial;
                        centerObjectSpriteRenderer.color =
                            _RadarCenterObject2D.colour;
                        centerObjectSpriteRenderer.sprite =
                            _RadarCenterObject2D.BlipSprite;
                        centerObjectSpriteRenderer.sortingOrder =
                            _RadarCenterObject2D.OrderInLayer;
                        centerObjectSpriteRenderer.gameObject.layer =
                            _RadarCenterObject2D.Layer;
                        _RadarCenterObject2D.Instanced = true;
                    }

                    #endregion

                    // if we are creating the center object as a prefab

                    #region Prefab

                    if (_RadarCenterObject2D._CreateBlipAs == CreateBlipAs.AsPrefab)
                    {
                        _RadarCenterObject2D.CenterBlip = Instantiate(_RadarCenterObject2D.prefab, transform.position,
                            Quaternion.identity);
                        _RadarCenterObject2D.CenterBlip.transform.parent = RadarDesign.BlipsParentObject;
                        _RadarCenterObject2D.CenterBlip.transform.position = transform.position;
                        _RadarCenterObject2D.CenterBlip.name = _RadarCenterObject2D.Tag;
                        _RadarCenterObject2D.CenterBlip.localScale = new Vector3(_RadarCenterObject2D.BlipSize,
                            _RadarCenterObject2D.BlipSize, _RadarCenterObject2D.BlipSize);
                        _RadarCenterObject2D.CenterBlip.GetComponent<Transform>().gameObject.layer =
                            _RadarCenterObject2D.Layer;
                        _RadarCenterObject2D.Instanced = true;
                    }

                    #endregion
                }

                var centerBlipTransform = _RadarCenterObject2D.CenterBlip.transform;


                #region Set Center Object 

                if (!_RadarCenterObject2D.CenterObject ||
                    _RadarCenterObject2D.CenterObject == RadarDesign.camera.transform)
                    try
                    {
                        _RadarCenterObject2D.CenterObject =
                            GameObject.FindGameObjectWithTag(_RadarCenterObject2D.Tag).transform;
                    }
                    catch
                    {
                        // if for some reson the center object is destroyed of disable d then we fal back to using the camera as the center object
                        _RadarCenterObject2D.CenterObject = RadarDesign.camera.transform;
                    }

                #endregion

                #region calculate distance and determine action to take based on the center blip distance 

                // we calculate the distance between the blip and this transform 


                var distance = Vector3.Distance(transform.position + (RadarDesign.Pan / RadarDesign.SceneScale), transform.position);

                if (distance > RadarDesign.TrackingBounds)
                {
                    // here we check if AlwaysShowCenterObject is true. If it is, we will let the center object remain in the radar 
                    if (_RadarCenterObject2D.AlwaysShowCenterObject)
                    {
                        if (!_RadarCenterObject2D.CenterBlip.gameObject.activeInHierarchy)
                            _RadarCenterObject2D.CenterBlip.gameObject.SetActive(true);
                    }
                    else
                    {
                        if (_RadarCenterObject2D.CenterBlip.gameObject.activeInHierarchy)
                            _RadarCenterObject2D.CenterBlip.gameObject.SetActive(false);
                    }
                }
                else
                {
                    if (!_RadarCenterObject2D.CenterBlip.gameObject.activeInHierarchy)
                        _RadarCenterObject2D.CenterBlip.gameObject.SetActive(true);
                }

                #endregion

                #region Scale Tracking


                var workingBlipScale = _RadarCenterObject2D.CenterObjectCanScaleByDistance ? _RadarCenterObject2D.BlipMinSize : _RadarCenterObject2D.BlipSize;


                var dynamicScale =
                    (distance < RadarDesign.TrackingBounds) ?


                    _RadarCenterObject2D.CenterObjectCanScaleByDistance ?
                               Mathf.Clamp(_RadarCenterObject2D.BlipMaxSize - (_RadarCenterObject2D.BlipMaxSize * (distance / RadarDesign.TrackingBounds))
                             , _RadarCenterObject2D.BlipMinSize
                             , _RadarCenterObject2D.BlipMaxSize)

                             :
                             _RadarCenterObject2D.BlipSize
                             :
                             _RadarCenterObject2D.AlwaysShowCenterObject ?
                              Mathf.Clamp(workingBlipScale - (workingBlipScale * (distance - RadarDesign.TrackingBounds))
                                        , workingBlipScale
                                        , workingBlipScale)
                                        :
                                        _RadarCenterObject2D.BlipSize
                             ;



                centerBlipTransform.localScale = new Vector3(dynamicScale, dynamicScale, dynamicScale);

                #endregion

                #region Position tracking

                //to place the center object at the center of the radar at all times and also make it use the pan offset we simply do the following 

                var centerObjectOffset = !_RadarCenterObject2D.AlwaysShowCenterObject
                    ? RadarDesign.Pan / RadarDesign.SceneScale
                    : Vector3.ClampMagnitude(RadarDesign.Pan / RadarDesign.SceneScale, RadarDesign.TrackingBounds);

                centerBlipTransform.localPosition = new Vector3(centerObjectOffset.x,
                    centerObjectOffset.z, 0);
                // = new Vector3(transform.position.x + CenterObjectOffset.x, transform.position.y + CenterObjectOffset.z, transform.position.z - 0.01f);

                #endregion

                #region Rotation tracking



                /*  if (_RadarCenterObject2D.IsTrackRotation && _RadarCenterObject2D.IsActive)
                  {
                      switch (_RadarCenterObject2D.rotatingMethod)
                      {
                          case RotatingMethod.singleAxis:

                              var axisValue = _RadarCenterObject2D.targetRotationAxis == TargetRotationAxis.useX ? _RadarCenterObject2D.CenterObject.transform.eulerAngles.x : _RadarCenterObject2D.targetRotationAxis == TargetRotationAxis.useY ? _RadarCenterObject2D.CenterObject.transform.eulerAngles.y : _RadarCenterObject2D.CenterObject.transform.eulerAngles.z;

                              centerBlipTransform.localEulerAngles = new Vector3(0, 0,
                       -axisValue - transform.rotation.eulerAngles.z);

                              break;
                          case RotatingMethod.multiAxis:

                              centerBlipTransform.localEulerAngles = new Vector3(
                                  _RadarCenterObject2D.lockX ? 0 : -_RadarCenterObject2D.CenterObject.transform.eulerAngles.x - transform.rotation.eulerAngles.x,
                                  _RadarCenterObject2D.lockY ? 0 : -_RadarCenterObject2D.CenterObject.transform.eulerAngles.y - transform.rotation.eulerAngles.y,
                                  _RadarCenterObject2D.lockZ ? 0 : -_RadarCenterObject2D.CenterObject.transform.eulerAngles.z - transform.rotation.eulerAngles.z);

                              break;

                      }

                  }*/
                if (_RadarCenterObject2D.IsTrackRotation && _RadarCenterObject2D.IsActive)
                {
                    switch (_RadarCenterObject2D.rotatingMethod)
                    {
                        case RotatingMethod.singleAxis:

                            var axisValue = _RadarCenterObject2D.targetRotationAxis == TargetRotationAxis.useX ? _RadarCenterObject2D.CenterObject.transform.eulerAngles.x : _RadarCenterObject2D.targetRotationAxis == TargetRotationAxis.useY ? _RadarCenterObject2D.CenterObject.transform.eulerAngles.y : _RadarCenterObject2D.CenterObject.transform.eulerAngles.z;

                            centerBlipTransform.localEulerAngles = new Vector3(0, 0,
                     -axisValue);

                            break;
                        case RotatingMethod.multiAxis:

                            centerBlipTransform.localEulerAngles = new Vector3(
                                _RadarCenterObject2D.lockX ? 0 : -_RadarCenterObject2D.CenterObject.transform.eulerAngles.x,
                                _RadarCenterObject2D.lockY ? 0 : -_RadarCenterObject2D.CenterObject.transform.eulerAngles.y,
                                _RadarCenterObject2D.lockZ ? 0 : -_RadarCenterObject2D.CenterObject.transform.eulerAngles.z);

                            break;

                    }

                }
                else

                    centerBlipTransform.rotation = new Quaternion(0, 0, 0, 0);



                #endregion
            }
            else
            {
                if (_RadarCenterObject2D.CenterBlip != null)
                    if (_RadarCenterObject2D.CenterBlip.gameObject.activeInHierarchy)
                        _RadarCenterObject2D.CenterBlip.gameObject.SetActive(false);

                _RadarCenterObject2D.CenterObject = RadarDesign.camera.transform;
            }

            #endregion
        }

        /// <summary>
        ///     Here we go about instancing all other blips
        /// </summary>
        private void CheckAndSetBlips()
        {
            #region Check and Set Blips

            // we go through all the blip type you create and then...
            foreach (var item in Blips)
            {
                var trackedObjectCount = item.gos.Count;

                #region Removal of BLips when using Recursive Optimization 

                if (item.optimization.objectFindingMethod == ObjectFindingMethod.Recursive)
                {
                    for (var i = 0; i < trackedObjectCount; i++)
                    {
                        var currentWorkingObject = item.gos[i];


                        if (currentWorkingObject == null)
                        {
                            DestroyImmediate(item.RadarObjectToTrack[i].gameObject);
                            item.DoRemoval = true;
                        }

                        if (item.optimization.RemoveBlipsOnTagChange)
                            if (currentWorkingObject != null)
                                if (currentWorkingObject.tag != item.Tag)
                                {

                                    DestroyImmediate(item.RadarObjectToTrack[i].gameObject);
                                    item.DoRemoval = true;
                                }

                        if (item.optimization.RemoveBlipsOnDisable)
                            if (currentWorkingObject != null)
                                if (!currentWorkingObject.activeInHierarchy)
                                {

                                    DestroyImmediate(item.RadarObjectToTrack[i].gameObject);
                                    item.DoRemoval = true;
                                }
                    }

                    if (item.DoRemoval)
                    {
                        item.RadarObjectToTrack.RemoveAll(x => x == null);
                    }
                }



                #endregion


                #region Find all objects that we want to track 

                switch (item.optimization.objectFindingMethod)
                {
                    case ObjectFindingMethod.Pooling:
                        if (item.optimization.SetPoolSizeManually)
                        {
                            if (BeginObjectInstanceCheck || trackedObjectCount < item.optimization.poolSize)
                            {
                                item.gos = GameObject.FindGameObjectsWithTag(item.Tag).ToList(); //DO AT END OF FRAME !!
                                if (item.optimization.RecalculatePoolSizeBasedOnFirstFoundObjects)
                                    if (item.optimization.poolSize > trackedObjectCount)
                                        item.optimization.poolSize = trackedObjectCount;


                            }
                        }
                        else
                        {
                            if (BeginObjectInstanceCheck)
                            {
                                item.gos = GameObject.FindGameObjectsWithTag(item.Tag).ToList(); //DO AT END OF FRAME !!

                            }
                        }

                        break;
                    case ObjectFindingMethod.Recursive:
                        if (item.optimization.RequireInstanceObjectCheck)
                        {

                            if (BeginObjectInstanceCheck || item.DoRemoval)
                            {
                                item.gos = GameObject.FindGameObjectsWithTag(item.Tag).ToList(); //DO AT END OF FRAME !!

                            }
                        }
                        else
                        {

                            item.gos = GameObject.FindGameObjectsWithTag(item.Tag).ToList(); //DO AT END OF FRAME !!
                        }
                        break;

                    default:
                        throw new ArgumentOutOfRangeException();
                }

                #endregion

                #region Ensure that our tracking line count and TrackedObjects= count are always correct ONLY FOR RECURSIVE OPTIMIZATION METHOD

                if (item.DoRemoval)
                    item.DoRemoval = false;

                trackedObjectCount = item.gos.Count;

                #endregion

                // if the blip type is set to active the following will execute
                if (item.IsActive)
                {
                    #region Instancing blips

                    // we will begin populating the list which will hold the blips by checking if the amount of things in the blip list is equal to the amount of theing we want to track
                    for (var a = item.RadarObjectToTrack.Count; a < trackedObjectCount; a++)
                    {
                        //  ListExt.Resize(item.RadarObjectToTrack, trackedObjectCount);

                        #region Sprites

                        if (item._CreateBlipAs == CreateBlipAs.AsSprite || item._CreateBlipAs == CreateBlipAs.AsMesh)
                        {
                            var blip = new GameObject();

                            //here we check if we need to add a pivot gameobject to the blip 

                            blip.transform.parent = RadarDesign.BlipsParentObject;
                            blip.transform.position = transform.position;
                            blip.name = item.Tag;
                            blip.AddComponent<SpriteRenderer>();
                            var blipSpriteRenderer = blip.GetComponent<SpriteRenderer>();
                            blipSpriteRenderer.material = item.BlipMaterial;
                            blipSpriteRenderer.color = item.colour;
                            blipSpriteRenderer.sprite = item.BlipSprite;
                            blipSpriteRenderer.sortingOrder = item.OrderInLayer;
                            blip.GetComponent<Transform>().gameObject.layer = item.Layer;
                            blip.transform.localScale = new Vector3(item.BlipSize, item.BlipSize, item.BlipSize);
                            item.RadarObjectToTrack.Add(blip.transform);

                        }

                        #endregion

                        #region Prefab

                        if (item._CreateBlipAs != CreateBlipAs.AsPrefab) continue;
                        {
                            var blip = Instantiate(item.prefab, transform.position, Quaternion.identity);
                            blip.transform.SetParent(RadarDesign.BlipsParentObject);
                            blip.transform.localScale = new Vector3(item.BlipSize, item.BlipSize, item.BlipSize);
                            blip.transform.position = transform.position;
                            blip.name = item.Tag;
                            blip.GetComponent<Transform>().gameObject.layer = item.Layer;
                            item.RadarObjectToTrack.Add(blip.transform);
                        }

                        #endregion
                    }

                    #endregion
                    if (item.RadarObjectToTrack.Count < trackedObjectCount)
                        return;
                    // we then sort through all the object in the gos list
                    for (var i = 0; i < trackedObjectCount; i++)
                    {
                        var currentWorkingRadarObjectToTrack = item.RadarObjectToTrack[i];
                        var currentWorkingRadarObjectToTrackGameObject = currentWorkingRadarObjectToTrack.gameObject;
                        var isRadarObjectToTrackActiveInHeirarchy =
                            currentWorkingRadarObjectToTrackGameObject.activeInHierarchy;

                        var currentWorkingObject = item.gos[i];

                        #region Removal of blips when using Pooling optimization mode

                        if (item.optimization.objectFindingMethod == ObjectFindingMethod.Pooling)
                        {
                            // if you ae using pooling then you should not be destroying your objets anyway. if you do. this annoying code will run
                            if (currentWorkingObject == null)
                            {
                                // remove and add back to the list

                                //  blips to the front of their respective lists This is a fast process

                                item.RadarObjectToTrack.Remove(currentWorkingRadarObjectToTrack);
                                item.RadarObjectToTrack.Add(currentWorkingRadarObjectToTrack);
                                foreach (var b in item.RadarObjectToTrack)
                                    b.gameObject.SetActive(false);

                                item.gos = GameObject.FindGameObjectsWithTag(item.Tag).ToList();
                                //DO AT END OF FRAME !! // dont let it come to this :( EVEN THOUGH THIS IS REALLY FASE :P
                                // in case you destroy objects that should be pooled we reset the pool size.
                                item.optimization.poolSize = item.gos.Count;




                                return;
                            }


                            if (item.optimization.RemoveBlipsOnTagChange)
                                if (currentWorkingObject.tag != item.Tag)
                                {
                                    // remove and add back to the list

                                    // blips to the front of their respective lists This is a fast process
                                    item.RadarObjectToTrack.Remove(currentWorkingRadarObjectToTrack);
                                    item.RadarObjectToTrack.Add(currentWorkingRadarObjectToTrack);
                                    foreach (var b in item.RadarObjectToTrack)
                                        b.gameObject.SetActive(false);

                                    item.gos = GameObject.FindGameObjectsWithTag(item.Tag).ToList();
                                    //DO AT END OF FRAME !! // dont let it come to this :( EVEN THOUGH THIS IS REALLY FASE :P
                                    // in case you destroy objects that should be pooled we reset the pool size.
                                    item.optimization.poolSize = item.gos.Count;



                                    return;
                                }

                            if (item.optimization.RemoveBlipsOnDisable)
                                if (!currentWorkingObject.activeInHierarchy)
                                    currentWorkingRadarObjectToTrackGameObject.SetActive(false);
                        }

                        #endregion

                        var currentWorkingObjectTransform = currentWorkingObject.transform;
                        var trackedObjectsPoition = currentWorkingObjectTransform.position;
                        var currentWorkingRadarObjectToTrackTransform = currentWorkingRadarObjectToTrack.transform;
                        var centerObjectsPosition = _RadarCenterObject2D.CenterObject.transform.position;

                        #region CheckAnd Set Distance

                        // the distance each blip is from the center of the radar is calculated now that we have access to everything we want to track
                        var distance =
                            Vector3.Distance(trackedObjectsPoition,
                                centerObjectsPosition - RadarDesign.Pan) /
                            RadarDesign.SceneScale;

                        #endregion

                        if (distance < RadarDesign.TrackingBounds && distance >= RadarDesign.InnerCullingZone)
                        {
                            #region Position Tracking

                            var trackedObjectPos = (trackedObjectsPoition -
                                                    (centerObjectsPosition -
                                                     RadarDesign.Pan)) / RadarDesign.SceneScale;
                            currentWorkingRadarObjectToTrackTransform.localPosition = new Vector3(trackedObjectPos.x,
                                (RadarDesign.TrackYPosition) ? trackedObjectPos.y : trackedObjectPos.z, -0.01f);

                            #endregion


                            #region Rotation Tracking

                            if (item.IsTrackRotation)
                            {
                                switch (item.rotatingMethod)
                                {
                                    case RotatingMethod.singleAxis:

                                        var axisValue = item.targetRotationAxis == TargetRotationAxis.useX ? currentWorkingObjectTransform.eulerAngles.x : item.targetRotationAxis == TargetRotationAxis.useY ? currentWorkingObjectTransform.eulerAngles.y : currentWorkingObjectTransform.eulerAngles.z;

                                        currentWorkingRadarObjectToTrackTransform.localEulerAngles = new Vector3(0, 0,
                                 -axisValue);

                                        break;
                                    case RotatingMethod.multiAxis:

                                        currentWorkingRadarObjectToTrackTransform.localEulerAngles = new Vector3(
                                            item.lockX ? 0 : -currentWorkingObjectTransform.eulerAngles.x,
                                            item.lockY ? 0 : -currentWorkingObjectTransform.eulerAngles.y,
                                            item.lockZ ? 0 : -currentWorkingObjectTransform.eulerAngles.z);

                                        break;

                                }

                            }
                            else
                                currentWorkingRadarObjectToTrackTransform.rotation = new Quaternion(0, 0, 0, 0);

                            #endregion

                            #region Scale Trcking

                            var currentBlipScale = item.BlipCanScleBasedOnDistance ? Mathf.Clamp(item.BlipMaxSize - (item.BlipMaxSize * (distance / RadarDesign.TrackingBounds)),
                                    item.BlipMinSize,
                                    item.BlipMaxSize) : item.BlipSize;
                            currentWorkingRadarObjectToTrackTransform.localScale = new Vector3(currentBlipScale, currentBlipScale, currentBlipScale);

                            #endregion


                            #region here we ensure that any blip that is not active must be made active

                            if (!isRadarObjectToTrackActiveInHeirarchy && currentWorkingObject.activeInHierarchy)
                                currentWorkingRadarObjectToTrackGameObject.SetActive(true);

                            #endregion
                        }

                        #region here we must disable all blips that enter the inner cullin zone or exced th tracking bounds

                        if (distance < RadarDesign.InnerCullingZone ||
                            distance > RadarDesign.TrackingBounds && !item.AlwaysShowBlipsInRadarSpace)
                            if (isRadarObjectToTrackActiveInHeirarchy)
                                currentWorkingRadarObjectToTrackGameObject.SetActive(false);

                        #endregion

                        #region Always show blips in radar space

                        if (!item.AlwaysShowBlipsInRadarSpace || !(distance >= RadarDesign.TrackingBounds)) continue;
                        {
                            #region Position Tracking

                            var trackedObjectPos = (trackedObjectsPoition -
                                                    (centerObjectsPosition -
                                                     RadarDesign.Pan)) / RadarDesign.SceneScale;
                            var offset = new Vector3(trackedObjectPos.x, trackedObjectPos.z, -0.01f);
                            currentWorkingRadarObjectToTrackTransform.localPosition = Vector3.ClampMagnitude(offset,
                                RadarDesign.TrackingBounds);

                            #endregion

                            #region Rotation Tracking
                            if (item.IsTrackRotation)
                            {
                                switch (item.rotatingMethod)
                                {
                                    case RotatingMethod.singleAxis:

                                        var axisValue = item.targetRotationAxis == TargetRotationAxis.useX ? currentWorkingObjectTransform.eulerAngles.x : item.targetRotationAxis == TargetRotationAxis.useY ? currentWorkingObjectTransform.eulerAngles.y : currentWorkingObjectTransform.eulerAngles.z;

                                        currentWorkingRadarObjectToTrackTransform.localEulerAngles = new Vector3(0, 0,
                                 -axisValue);

                                        break;
                                    case RotatingMethod.multiAxis:

                                        currentWorkingRadarObjectToTrackTransform.localEulerAngles = new Vector3(
                                            item.lockX ? 0 : -currentWorkingObjectTransform.eulerAngles.x,
                                            item.lockY ? 0 : -currentWorkingObjectTransform.eulerAngles.y,
                                            item.lockZ ? 0 : -currentWorkingObjectTransform.eulerAngles.z);

                                        break;

                                }

                            }
                            else
                                currentWorkingRadarObjectToTrackTransform.rotation = new Quaternion(0, 0, 0, 0);


                            #endregion

                            #region Re-Scale Tracking

                            if (distance > RadarDesign.TrackingBounds)
                            {

                                var workingBlipScale = item.BlipCanScleBasedOnDistance ? item.BlipMinSize : item.BlipSize;

                                var dynamicScale =
                                               Mathf.Clamp(workingBlipScale - (workingBlipScale * (distance - RadarDesign.TrackingBounds))
                                             , workingBlipScale
                                             , workingBlipScale);

                                currentWorkingRadarObjectToTrackTransform.localScale = new Vector3(dynamicScale,
                                    dynamicScale,
                                    dynamicScale);
                            }

                            #endregion

                            // here we ensure that any blip outside of the tracking bounds must be enabled
                            if (!isRadarObjectToTrackActiveInHeirarchy && currentWorkingObject.activeInHierarchy)
                                currentWorkingRadarObjectToTrackGameObject.SetActive(true);
                        }

                        #endregion
                    }
                }
                else
                {
                    #region turn off all blips if blip type is set to be inactive

                    if (item.RadarObjectToTrack.Count != 0)
                    {
                        for (var i = 0; i < trackedObjectCount; i++)
                        {
                            item.RadarObjectToTrack[i].gameObject.SetActive(false);
                        }
                    }

                    #endregion
                }

                if (item.RadarObjectToTrack.Count > trackedObjectCount)
                {
                    var difCount = item.RadarObjectToTrack.Count - trackedObjectCount;

                    for (int x = 0; x < difCount; x++)
                    {
                        Destroy(item.RadarObjectToTrack[x].gameObject);
                        item.RadarObjectToTrack[x] = null;

                    }
                    item.RadarObjectToTrack.RemoveAll(x => x == null);
                }
            }

            #endregion

            if (BeginObjectInstanceCheck) BeginObjectInstanceCheck = false;
        }

        /// <summary>
        ///     here we set up and reposition the minimap
        /// </summary>
        private void Minimap()
        {
            if (!RadarDesign._2DSystemsWithMinimapFunction) return;

            #region creationg the minimap

            if (!minimapModule.generated)
            {
                var miniMap = new GameObject("MiniMap");
                miniMap.transform.localScale = transform.localScale;
                miniMap.transform.parent = transform;
                miniMap.transform.localPosition = Vector3.zero;
                var mapPivot = new GameObject("map Pivot");
                mapPivot.transform.parent = miniMap.transform;
                mapPivot.transform.localScale = Vector3.one;
                minimapModule.MapPivot = mapPivot;
                mapPivot.transform.localPosition = Vector3.zero;
                var map = new GameObject("map");
                map.transform.parent = mapPivot.transform;
                map.transform.localPosition = Vector3.zero;
                map.transform.localScale = Vector3.one;
                var mask = new GameObject("Minimap Mask");
                mask.transform.parent = miniMap.transform;
                minimapModule.Mask = mask;
                mask.AddComponent<SpriteRenderer>();
                mask.GetComponent<SpriteRenderer>().sprite = (minimapModule.UseCustomMapMaskShape && minimapModule.CustomMapMaskShape != null) ? minimapModule.CustomMapMaskShape : minimapModule.MaskSprite();
                mask.GetComponent<SpriteRenderer>().sortingOrder = minimapModule.OrderInLayer;
                mask.GetComponent<SpriteRenderer>().sharedMaterial = minimapModule.MaskMaterial;
                mask.transform.localScale = Vector3.one;
                mask.transform.localPosition = new Vector3(0, 0, 0.01f);
                mask.layer = minimapModule.layer;
                minimapModule.Map = map;

                if (minimapModule.mapType == MapType.Realtime)
                {
                    map.AddComponent<MeshFilter>().sharedMesh = minimapModule.ProceduralMapQuad();
                    // create a new masked material on the fly so that we dont overwrite any preexisting matrials in the project
                    // and use it as the map material
                    var mapRenderTextureMaterial = new Material(minimapModule.MapMaterial.shader)
                    {
                        mainTexture = minimapModule.renderTexture
                    };
                    // use the render texture as the main texture
                    // Add a mesh renderer and set its shared materia lto be the MapRenderTextureMaterial
                    var mapRenderer = map.AddComponent<MeshRenderer>();
                    mapRenderer.sharedMaterial = mapRenderTextureMaterial;
                    mapRenderer.receiveShadows = false;
                    mapRenderer.lightProbeUsage = LightProbeUsage.Off;
                    mapRenderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
                    mapRenderer.sortingOrder = minimapModule.OrderInLayer;
                    // Map.AddComponent<RT2S>();
                    //  Map.GetComponent<RT2S>().renderTexture = minimapModule.renderTexture;
                }
                else
                {
                    map.AddComponent<SpriteRenderer>();
                    map.GetComponent<SpriteRenderer>().sprite = minimapModule.MapTexture;
                    map.GetComponent<SpriteRenderer>().sharedMaterial = minimapModule.MapMaterial;
                    map.GetComponent<SpriteRenderer>().sortingOrder = minimapModule.OrderInLayer;
                }
                map.layer = minimapModule.layer;
                minimapModule.SavedSceneScale = RadarDesign.SceneScale;
                minimapModule.SavedMapScale = minimapModule.MapScale;
                if (!minimapModule.calibrate)
                    minimapModule.Scalingfactor = minimapModule.SavedMapScale / minimapModule.SavedSceneScale;
                minimapModule.generated = true;
                miniMap.transform.localEulerAngles = new Vector3(0, 0, 0);
            }

            #endregion

            #region Map Positioning

            if (minimapModule.mapType == MapType.Static)
            {
                if (minimapModule.Refreshedmap)
                {
                    minimapModule.StartPosition = _RadarCenterObject2D.CenterObject.transform.position;
                    minimapModule.Refreshedmap = false;
                }

                var trackedObjectPos = -((_RadarCenterObject2D.CenterObject.transform.position - minimapModule.StartPosition) - RadarDesign.Pan) /
                                       RadarDesign.SceneScale;

                minimapModule.Map.transform.localPosition = new Vector3(trackedObjectPos.x, trackedObjectPos.z,
                    -0.01f);

            }
            else
            {
                var trackedObjectPos = _RadarCenterObject2D.CenterObject.transform.position - RadarDesign.Pan;
                 minimapModule.RealtimeMinimapCamera.transform.position = new Vector3(
                     trackedObjectPos.x,
                     trackedObjectPos.y +  (RadarDesign.TrackYPosition? 0:  minimapModule.CameraHeight),
                     trackedObjectPos.z + (RadarDesign.TrackYPosition ? minimapModule.CameraHeight: 0));


            }

            #endregion

            #region Map Scale

            if (minimapModule.calibrate) return;
            if (minimapModule.mapType == MapType.Static)
            {
                var scaleOffset = RadarDesign.SceneScale - minimapModule.SavedSceneScale;

                var scale = minimapModule.SavedMapScale -
                            scaleOffset * minimapModule.Scalingfactor /
                            (RadarDesign.SceneScale / minimapModule.SavedSceneScale);
                minimapModule.Map.transform.localScale = new Vector3(scale, scale, scale);
            }
            else
            {
                minimapModule.RealtimeMinimapCamera.orthographicSize = RadarDesign.SceneScale;
            }

            #endregion


            #region Map rotation
            minimapModule.MapPivot.transform.localEulerAngles = new Vector3(0, 0, RadarDesign.RadarRotationOffset);
            #endregion
        }

        /// <summary>
        ///  This allows you to set a new static map texture from a custom script
        /// </summary>
        /// <param name="sprite"></param>
        public void SwapStaticMinimapTexture(Sprite sprite)
        {
            minimapModule.Map.GetComponent<SpriteRenderer>().sprite = sprite;
            minimapModule.Refreshedmap = true;
        }

        /// <summary>
        ///     Here we determine what 'Design layers' are to be rotates and what object rotation they will match proportionally |
        ///     inversely and with a damping
        /// </summary>
        private void RotateSpecifics()
        {
            #region Rotating specific design layers

            foreach (var rotationTarget in RadarDesign.RotationTargets)
            {
                if (rotationTarget.UseRotationTarget)
                {
                    if (!rotationTarget.Target)
                        switch (rotationTarget.ObjectToTrack)
                        {
                            case TargetObject.FindObject:
                                try
                                {
                                    if (rotationTarget.FindingName.Length > 0)
                                        rotationTarget.Target = GameObject.Find(rotationTarget.FindingName);
                                }
                                catch
                                {
                                    // ignored
                                }
                                break;
                            case TargetObject.ObjectWithTag:
                                try
                                {
                                    if (rotationTarget.tag.Length > 0)
                                        rotationTarget.Target = GameObject.FindWithTag(rotationTarget.tag);
                                }
                                catch
                                {
                                    // ignored
                                }
                                break;
                            case TargetObject.InstancedBlip:
                                try
                                {
                                    if (rotationTarget.InstancedObjectToTrackBlipName.Length > 0)
                                        rotationTarget.Target =
                                            RadarDesign.BlipsParentObject.transform.Find(rotationTarget.InstancedObjectToTrackBlipName).gameObject;
                                }
                                catch
                                {
                                    // ignored
                                }
                                break;
                            case TargetObject.ThisObject:
                                break;
                            default:
                                throw new ArgumentOutOfRangeException();
                        }

                    switch (rotationTarget.target)
                    {
                        case TargetBlip.InstancedBlip:
                            try
                            {
                                if (rotationTarget.InstancedTargetBlipname.Length > 0)
                                    rotationTarget.TargetedObject =
                                       RadarDesign.BlipsParentObject.transform.Find(rotationTarget.InstancedTargetBlipname).gameObject;
                            }
                            catch
                            {
                                // ignored
                            }
                            break;
                        case TargetBlip.ThisObject:
                            break;
                        default:
                            throw new ArgumentOutOfRangeException();
                    }

                    if (rotationTarget.TargetedObject && rotationTarget.Target)
                        rotationTarget.TargetedObject.transform.localEulerAngles = (new Vector3(
                   0,
                   0,
                   rotationTarget.UseY
                        ? (rotationTarget.rotations == Rotations.Proportional
                            ? -rotationTarget.Target.transform.eulerAngles.y
                            : rotationTarget.Target.transform.eulerAngles.y)
                        : (rotationTarget.rotations == Rotations.Proportional
                            ? -rotationTarget.Target.transform.eulerAngles.z
                            : rotationTarget.Target.transform.eulerAngles.z)
                    ) / 100) * (100 - rotationTarget.RotationDamping);
                }
            }

            #endregion
        }

        #region variables (View source code listed aove for reference to these 4 classes, if you wish to replave these variables you will have to rename the classes to prevent clashing )

        /// <summary>
        /// The object being displayed at the center of your radar
        /// </summary>
        [HideInInspector]
        public RadarCenterObject2D _RadarCenterObject2D;

        /// <summary>
        /// all other radar blips 
        /// </summary>
        [HideInInspector]
        public List<RadarBlips2D> Blips = new List<RadarBlips2D>();

        /// <summary>
        /// Radar Design area 
        /// </summary>
        [HideInInspector]
        public RadarDesign2D RadarDesign = new RadarDesign2D();

        /// <summary>
        /// Minimap modeule
        /// </summary>
        [HideInInspector]
        public MiniMapModule minimapModule = new MiniMapModule();

        #endregion
    }
}