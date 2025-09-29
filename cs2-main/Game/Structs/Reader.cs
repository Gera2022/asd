using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Swed64;
using System.Numerics;
using cs2.Game.Objects;

namespace cs2.Game.Structs
{
    public class Reader
    {
        Swed swed;

        public Reader(Swed swed) { this.swed = swed; }

        public List<Vector3> ReadBones(nint boneAddress)
        {
            byte[] boneBytes = swed.ReadBytes(boneAddress, 27 * 32 + 16); // get max, 27 = id, 32 = step
            List<Vector3> bones = new List<Vector3>();
            foreach (var boneId in Enum.GetValues(typeof(boneIds))) // loop through enum
            {
                float x = BitConverter.ToSingle(boneBytes, (int)boneId * 32 + 0);
                float y = BitConverter.ToSingle(boneBytes, (int)boneId * 32 + 4); //float = 4 bytes
                float z = BitConverter.ToSingle(boneBytes, (int)boneId * 32 + 8);

                Vector3 currentBone = new Vector3(x, y, z);
                bones.Add(currentBone);
            }
            return bones;
        }

        public List<Vector2> ReadBones2D(List<Vector3> bones, ViewMatrix viewMatrix, Vector2 screenSize)
        {
            List<Vector2> bones2D = new List<Vector2>();
            foreach (Vector3 bone in bones)
            {
                Vector2 bone2D = Calculate.WorldToScreenBones(viewMatrix, bone, (int)screenSize.X, (int)screenSize.Y);
                bones2D.Add(bone2D);
            }
            return bones2D;
        }

        public ViewMatrix readMatrix(nint matrixAddress)
        {
            var viewMatrix = new ViewMatrix();
            var matrix = swed.ReadMatrix(matrixAddress);

            // convert into our class

            // first row 
            viewMatrix.m11 = matrix[0];
            viewMatrix.m12 = matrix[1];
            viewMatrix.m13 = matrix[2];
            viewMatrix.m14 = matrix[3];

            // second 
            viewMatrix.m21 = matrix[4];
            viewMatrix.m22 = matrix[5];
            viewMatrix.m23 = matrix[6];
            viewMatrix.m24 = matrix[7];

            // third 
            viewMatrix.m31 = matrix[8];
            viewMatrix.m32 = matrix[9];
            viewMatrix.m33 = matrix[10];
            viewMatrix.m34 = matrix[11];

            // fourth 
            viewMatrix.m41 = matrix[12];
            viewMatrix.m42 = matrix[13];
            viewMatrix.m43 = matrix[14];
            viewMatrix.m44 = matrix[15];

            return viewMatrix;
        }
    }
}
