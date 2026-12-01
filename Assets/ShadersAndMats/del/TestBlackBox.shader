Shader "Masked/TestBlackBox"
{
    SubShader
    {
        Tags { "Queue" = "Geometry+10" }

        Pass
        {
            ZWrite On
            ColorMask 0
        }
    }
}
