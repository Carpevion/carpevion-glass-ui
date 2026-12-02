# Functional validation matrix

Status: source review only; tests added but not executed. Do not treat this as a device certification.

| Area | Required acceptance check |
|---|---|
| Shader | Tint, frost, rim, refraction, radius, alpha and no-capture fallback |
| Materials | Disable/re-enable, destroy, masks, resizing and multiple instances |
| Controls | TMP and legacy buttons, text, dropdowns, inputs; toggle, slider, scrollbar, scroll view |
| Input | Mouse, touch, keyboard navigation, disabled state, release outside, XR tracked pointer |
| Rendering | Built-in, URP 14, URP 17 RenderGraph; camera stacking and multiple cameras |
| Platforms | Windows, Android, Quest stereo, mobile performance and WebGL |
| Sample | Generate scene, import TMP essentials, play and interact with every control |

For package tests, add "com.balu.unity-liquid-glass" to the host manifest testables array and install Unity Test Framework. Run Edit Mode tests, then perform the manual matrix in Play Mode and on actual target hardware. Record editor version, pipeline, GPU and screenshots. 
