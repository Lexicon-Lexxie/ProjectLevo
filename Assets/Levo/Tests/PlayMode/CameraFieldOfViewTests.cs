using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Levo.Player;

namespace Levo.Tests
{
    public class CameraFieldOfViewTests : PlayModeTestBase
    {
        Camera MakeCamera(bool physical)
        {
            var go = Create("Cam");
            go.SetActive(false);                          // so Awake waits until the camera is set up
            var cam = go.AddComponent<Camera>();
            cam.fieldOfView = 40f;
            cam.usePhysicalProperties = physical;
            return cam;
        }

        [UnityTest]
        public IEnumerator Normal_Component_sets_the_camera_field_of_view()
        {
            var cam = MakeCamera(false);
            var fov = cam.gameObject.AddComponent<CameraFieldOfView>();
            SetField(fov, "fieldOfView", 90f);
            cam.gameObject.SetActive(true);
            yield return null;

            Assert.AreEqual(90f, cam.fieldOfView, 0.01f);
        }

        [UnityTest]
        public IEnumerator Normal_Physical_camera_mode_is_switched_off_so_the_value_takes_effect()
        {
            var cam = MakeCamera(true);
            var fov = cam.gameObject.AddComponent<CameraFieldOfView>();
            cam.gameObject.SetActive(true);
            yield return null;

            Assert.IsFalse(cam.usePhysicalProperties);
            Assert.AreEqual(FovMath.Default, cam.fieldOfView, 0.01f);
        }

        [UnityTest]
        public IEnumerator Boundary_Setting_an_extreme_value_is_clamped()
        {
            var cam = MakeCamera(false);
            var fov = cam.gameObject.AddComponent<CameraFieldOfView>();
            cam.gameObject.SetActive(true);
            yield return null;

            fov.FieldOfView = 500f;
            Assert.AreEqual(FovMath.Max, cam.fieldOfView, 0.01f);
            fov.FieldOfView = float.NaN;
            Assert.AreEqual(FovMath.Default, cam.fieldOfView, 0.01f);
        }

        [UnityTest]
        public IEnumerator Failure_No_camera_logs_an_error_and_disables_the_script()
        {
            var go = Create("NoCamera");
            go.SetActive(false);
            var fov = go.AddComponent<CameraFieldOfView>();
            LogAssert.Expect(LogType.Error, new System.Text.RegularExpressions.Regex("CameraFieldOfView needs a Camera"));
            go.SetActive(true);
            yield return null;

            Assert.IsFalse(fov.enabled);
        }
    }
}
