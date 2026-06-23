## Transparency

Example application that uses transparency effect present in windows vista/7, using the `AlphaBlend` function present in GDI.

The master branch is made with net 10 so it won't work on windows vista. The `vista-support` branch is made with .NET Framework 4.6.1 and should work on Windows Vista and above.

To see the effects on modern windows, install [DwmBlurGlass](https://github.com/Maplespe/DWMBlurGlass). This should also work with the `SetWindowCompositionAttribute` `ACCENT_STATE` effects or the `DwmSetWindowAttribute` `ACCENT_POLICY` effects

![Image showing alpha transperency](https://i.imgur.com/hSCXOkV.png)

Based on the guide here (3 parts):

https://parnassus.co/transparent-graphics-with-pure-gdi-part-1/
<br>
https://parnassus.co/transparent-graphics-with-pure-gdi-part-1-12/
<br>
https://parnassus.co/transparent-graphics-with-pure-gdi-part-2-and-introducing-the-ttransparentcanvas-class/

and [transparent-canvas](https://github.com/vintagedave/transparent-canvas), which is probably better written then this