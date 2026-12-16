using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Numerics;

namespace AlgorithmEx.Model
{
    public class Imgproc
    {
        static public int hight, weight, EffMaxHeight, blindpoint, cloudminiposition;
        static public List<Point> BoundaryPOINT = new List<Point>();
        static public int biHeight;
        static public int biWidth;
        static public int biBitCount;
        public float[,] YUV_Y = new float[biWidth, biHeight];
        // public float[,] YUV_Y = new float[250, 250];
        static public int nDiffGray = 0;
        //  public List<List<float>> YUV_Y =new List<List<float>>(250) ;

        const int _EdgeAll = 0;
        const int _EdgeH = 1;
        const int _EdgeV = 2;
        const int _EdgeCW = 3;
        const int _EdgeCCW = 4;
        const double PI = 3.1415926;
        // public static const float PI = 3.1415926f; 
        public int WIDTHBYTES(int bits)
        {
            int a;
            a = (((bits) + 31) / 32 * 4);
            return a;
        }
        public void SetPixel(int x, int y, byte color)
        {

            YUV_Y[x, y] = (float)color;
        }
        void InitPixels(byte color)
        {
            //获得图像高、宽
            int nHeight = GetHeight();
            int nWidth = GetWidthPixel();

            int i, j;//行、列循环变量

            //逐行扫描图像，依次对每个像素设置color灰度

            for (i = 0; i < GetHeight(); i++)
            {
                for (j = 0; j < GetWidthPixel(); j++)
                {
                    SetPixel(j, i, color);
                }//for j
            }//for i
        }



        /*******************
        CImg CImg::operator + (CImg gray)

        功能：图像按位加

        参数：
            CImg 对象

        返回值:
            CImg 相加后的 CImg 类图像对象
        *******************/
        Imgproc add(Imgproc gray)
        {
            Imgproc grayRet = new Imgproc(); //返回图像


            //取得图像的高和宽
            int nHeight = GetHeight();
            int nWidth = GetWidthPixel();

            int i, j;//循环变量

            //不能在CImg类对象中直接进行像素相加，因为相加的结果可能超过255
            List<List<int>> GrayMat = new List<List<int>>();//求和后暂存图像的灰度点阵
            List<int> vecRow = new List<int>(nWidth) { 0 }; //GrayMat中的一行（初始化为0）
            for (i = 0; i < nHeight; i++)
            {
                GrayMat.Add(vecRow);
            }

            //最大、最小灰度和值
            int nMax = 0;
            int nMin = 255 * 2;

            //逐行扫描图像
            for (i = 0; i < nHeight; i++)
            {
                for (j = 0; j < nWidth; j++)
                {
                    //按位相加
                    GrayMat[i][j] = GetGray(j, i) + gray.GetGray(j, i);

                    //统计最大、最小值
                    if (GrayMat[i][j] > nMax)
                        nMax = GrayMat[i][j];
                    if (GrayMat[i][j] < nMin)
                        nMin = GrayMat[i][j];
                }// j
            }// i


            //将GrayMat的取值范围重新归一化到[0, 255]
            int nSpan = nMax - nMin;

            for (i = 0; i < nHeight; i++)
            {
                for (j = 0; j < nWidth; j++)
                {
                    byte bt;
                    if (nSpan > 0)
                        bt = (byte)((GrayMat[i][j] - nMin) * 255 / nSpan);
                    else if (GrayMat[i][j] <= 255)
                        bt = (byte)GrayMat[i][j];
                    else
                        bt = 255;

                    grayRet.SetPixel(j, i, bt);


                }// for j
            }// for i



            return grayRet;
        }
        /**************************************************
       int GetWidthByte()

        功能：
	        返回CImg实例中的图像每行占用的字节数
        限制：
	        无

        参数：
	        无
        返回值：
	        int类型，返回图像每行占用的字节数
        ***************************************************/
        public int GetWidthByte()
        {
            return WIDTHBYTES((biWidth) * biBitCount);

        }

        /**************************************************
        int GetWidthPixel()

        功能：
            返回CImg实例中的图像每行的像素数目，即横向分辨率或宽度
        限制：
            无

        参数：
            无
        返回值：
            int类型，返回图像每行的像素数目
        ***************************************************/
        public int GetWidthPixel()
        {
            return biWidth;
        }

        /**************************************************
       int GetHeight()

        功能：
            返回CImg实例中的图像每列的像素数目，即纵向分辨率或高度
        限制：
            无

        参数：
            无
        返回值：
            int类型，返回图像每列的像素数目
        ***************************************************/
        public int GetHeight()
        {

            return biHeight;
        }
        /**************************************************
       inline BYTE CImg::GetGray(int x, int y)

       功能：
           返回指定坐标位置像素的灰度值

       参数：
           int x, int y
               指定的像素横、纵坐标值
       返回值：
           给定像素位置的灰度值
       ***************************************************/
        byte GetGray(int x, int y)
        {
            byte byte1;

            // 灰度化
            byte1 = (byte)YUV_Y[x, y];

            return byte1;
        }
        /**************************************************
        long GetFreqWidth(bool isExtending = true)

        功能：
            返回频域滤镜或频域图像应有的宽度

        参数：
            bool isExtending
                指定对宽度的整定拟合采取的方法，
                true为扩展，对应用给定颜色补齐图像的右侧；
                false为压缩，对应从右侧裁剪图像。
                默认值为true。

        返回值：
            long类型，整定后的宽度计算结果
        ***************************************************/

        public long GetFreqWidth(bool isExtending = true)
        {
            long w = 1;

            while (w * 2 <= GetWidthPixel())
            {
                w *= 2;
            }

            // 如果需要扩展图像宽度，且图像宽度不恰好是2整数幂，则：
            if ((w != GetWidthPixel()) && (isExtending))
            {
                w *= 2;
            }

            return w;
        }
        /**************************************************
        long GetFreqHeight(bool isExtending = true)

        功能：
            返回频域滤镜或频域图像应有的高度

        参数：
            BOOL isExtending
                指定对宽度的整定拟合采取的方法，
                true为扩展，对应用给定颜色补齐图像的底部；
                false为压缩，对应从底部裁剪图像。
                默认值为true。

        返回值：
            LONG类型，整定后的高度计算结果
        ***************************************************/

        public long GetFreqHeight(bool isExtending = true)
        {
            long h = 1;

            while (h * 2 <= GetHeight())
            {
                h *= 2;
            }

            // 如果需要扩展图像高度，且图像高度不恰好是2整数幂，则：
            if ((h != GetHeight()) && (isExtending))
            {
                h *= 2;
            }

            return h;
        }



        /**************************************************
       int DetectThreshold(int nMaxIter, int &nDiffRet)

       功能：
           利用迭代法自动确定阈值

       参数：
           int nMaxIter：最大迭代次数
           int &nDiffRet：	使用给定阈值确定的的亮区与暗区平均灰度的差异值
       返回值：
           int类型，算法所确定的阈值
       ***************************************************/

        public int DetectThreshold(int nMaxIter)
        {
            int nThreshold;
            // nDiffRet = 0;
            // 直方图数组
            int[] nHistogram = new int[256];
            int i, j;
            byte bt;
            int nMin = 0;
            int nMax = 255;
            // 扫描图像,计算出最大、最小灰度和直方图
            for (j = blindpoint; j < GetHeight(); j++)
            {
                for (i = 0; i < GetWidthPixel(); i++)
                {
                    bt = this.GetGray(i, j);

                    if (bt < nMin)
                        nMin = bt;
                    if (bt > nMax)
                        nMax = bt;

                    nHistogram[bt]++;

                }
            }

            int nTotalGray = 0; //灰度值的和
            int nTotalPixel = 0; //像素数的和
            int nNewThreshold = (nMax + nMin) / 2; //初始阈值

            nDiffGray = nMax - nMin;

            if (nMax == nMin)
                nThreshold = nNewThreshold;

            else
            {
                nThreshold = 0;

                // 迭代开始,直到迭代次数达到100或新阈值与上一轮得到的阈值相等，迭代结束
                for (int nIterationTimes = 0; nThreshold != nNewThreshold && nIterationTimes < nMaxIter; nIterationTimes++)
                {
                    nThreshold = nNewThreshold;
                    nTotalGray = 0;
                    nTotalPixel = 0;

                    //计算图像中小于当前阈值部分的平均灰度
                    for (i = nMin; i < nThreshold; i++)
                    {
                        nTotalGray += nHistogram[i] * i;
                        nTotalPixel += nHistogram[i];
                    }
                    int nMean1GrayValue = nTotalPixel == 0 ? 0 : nTotalGray / nTotalPixel;



                    nTotalGray = 0;
                    nTotalPixel = 0;

                    //计算图像中大于当前阈值部分的平均灰度
                    for (i = nThreshold + 1; i <= nMax; i++)
                    {
                        nTotalGray += nHistogram[i] * i;
                        nTotalPixel += nHistogram[i];
                    }
                    int nMean2GrayValue = nTotalPixel == 0 ? 0 : nTotalGray / nTotalPixel;


                    nNewThreshold = (nMean1GrayValue + nMean2GrayValue) / 2; //计算出新的阈值
                    nDiffGray = Math.Abs(nMean1GrayValue - nMean2GrayValue);
                }
            }

            return nThreshold;
        }


        /**************************************************
         void Threshold(List<List<float>> Gray, BYTE bThre)

         功能：
             图像的阈值变换
         限制：
             只能处理灰度图像

         参数：
             CImgProcess * pTo
                 输出CImgProcess对象的指针
             BYTE bThre
                 设置的基准阈值
         返回值：
             无
         ***************************************************/

        public void Threshold(Imgproc Gray, byte bThre)
        {
            int i, j;
            byte bt;
            for (j = 0; j < biHeight; j++)
            {
                for (i = 0; i < biWidth; i++)
                {
                    bt = GetGray(i, j);

                    if (bt < bThre)
                    {
                        bt = 0;
                    }
                    else
                    {
                        bt = 255;
                    }

                    Gray.SetPixel(i, j, bt);
                }
            }


        }
        /**************************************************
        void CImgProcess::AutoThreshold(CImgProcess *pTo)

        功能：
            图像的自动阈值化

        参数：
            CImgProcess * pTo
                输出CImgProcess对象的指针

        返回值：
            无
        ***************************************************/

        public void AutoThreshold(Imgproc pTo)
        {


            byte nThres = (byte)DetectThreshold(100);//取得分割阈值，最大迭代次数为100

            Threshold(pTo, nThres); //阈值分割


        }
        /*******************
        void Template(CImgProcess *pTo, 
                                 int nTempH, int nTempW, 
                                 int nTempMY, int nTempMX, FLOAT *pfArray, FLOAT fCoef)

        功能：模板操作

        注：该函数用指定的模板（任意大小）来对图像进行操作，参数iTempH指定模板
            的高度，参数iTempW指定模板的宽度，参数iTempMX和iTempMY指定模板的中心
            元素坐标，参数fpArray指定模板元素，fCoef指定系数。

        参数：
            CImgProcess* pTo：输出图像的 CImgProcess 指针
            int   nTempH：模板的高度
            int   nTempW： 模板的宽度
            int   nTempMY：模板的中心元素Y坐标 ( <= iTempH - 1)
            int   nTempMX：模板的中心元素X坐标 ( <= iTempW - 1)
            FLOAT * fpArray：指向模板数组的指针
            FLOAT fCoef：模板系数

        返回值:
            无
        *******************/
        public void Template(Imgproc pTo, int nTempH, int nTempW, int nTempMY, int nTempMX, float[] pfArray, float fCoef)
        {


            int i, j; //循环变量

            //扫描图像进行模板操作
            for (i = nTempMY; i < GetHeight() - (nTempH - nTempMY) + 1; i++)
            {
                for (j = nTempMX; j < GetWidthPixel() - (nTempW - nTempMX) + 1; j++)
                {
                    // (j,i)为中心点
                    float fResult = 0;
                    for (int k = 0; k < nTempH; k++)
                    {
                        for (int l = 0; l < nTempW; l++)
                        {
                            //计算加权和
                            fResult += GetGray(j + l - nTempMX, i + k - nTempMY) * pfArray[k * nTempW + l];
                        }
                    }

                    // 乘以系数
                    //fResult *= fCoef;
                    fResult = fResult * fCoef;
                    // 取正
                    fResult = (float)Math.Abs(fResult); //锐化时有可能出现负值

                    byte byte1;
                    if (fResult > 255)
                        byte1 = 255;
                    else
                        byte1 = (byte)(fResult + 0.5); //四舍五入

                    pTo.SetPixel(j, i, byte1);
                }//for j
            }//for i
        }
        /**************************************************
         BOOL CImgProcess::EdgePrewitt(CImgProcess * pTo, BYTE bThre, BYTE bEdgeType, BOOL bThinning, BOOL bGOnly)

         功能：
             边缘寻找，使用Prewitt算子

         参数：
             CImgProcess * pTo
                 指向输出图像的指针
             BYTE bThre
                 认定边缘的阈值，默认为0，即自动确定阈值
             BYTE bEdgeType
                 _EdgeAll-所有边缘 _EdgeH-水平边缘 _EdgeV-垂直边缘 _EdgeCW-45度边缘 _EdgeCCW-135度边缘 其它-无效
             BOOL bThinning
                 决定是否进行边缘细化，默认为true，即执行边缘细化
             BOOL bGOnly
                 决定是否仅输出梯度图像，默认为false，即输出阈值化后的二值图像。
                 当此参数为true时，bThre参数和bThinning参数将被忽略

         返回值：
             布尔类型，true为成功，false为失败
         ***************************************************/

        public bool EdgePrewitt(Imgproc pTo, byte bThre, byte bEdgeType, bool bThinning, bool bGOnly)
        {

            // 定义模板数据
            // 水平边缘
            float[] cfPrewittH ={ -1, -2, -1,
                                         0,  0,  0,
                                         1,  2,  1 };
            // 垂直边缘
            float[] cfPrewittV = {
                    -1,  0,  1,
                    -2,  0,  2,
                    -1,  0,  1 };
            // 45度边缘
            float[] cfPrewittCW = {
                    -2, -1,  0,
                    -1,  0,  1,
                     0,  1,  2 };
            // 135度边缘
            float[] cfPrewittCCW = {
                     0,  1,  2,
                    -1,  0,  1,
                    -2, -1,  0 };

            // 临时CImgProcess变量
            Imgproc imgTemp = new Imgproc();
            Imgproc imgMid = new Imgproc();


            // 根据选择的边缘类型应用模板
            switch (bEdgeType)
            {
                case 0:     // 所有边缘


                    Template(imgTemp, 3, 3, 1, 1, cfPrewittH, 1);
                    Template(imgMid, 3, 3, 1, 1, cfPrewittV, 1);
                    imgTemp = imgTemp.add(imgMid);
                    Template(imgMid, 3, 3, 1, 1, cfPrewittCW, 1);
                    imgTemp = imgTemp.add(imgMid);
                    Template(imgMid, 3, 3, 1, 1, cfPrewittCW, 1);
                    imgTemp = imgTemp.add(imgMid);
                    break;

                //Template(imgTemp, 3, 3, 1, 1, (float*)cfPrewittH, 1);
                //break;
                case 1:     // 水平边缘
                    Template(imgTemp, 3, 3, 1, 1, cfPrewittH, 1);
                    break;

                case 2:     // 垂直边缘
                    Template(imgTemp, 3, 3, 1, 1, cfPrewittV, 1);
                    break;

                case 3:     // 45度边缘
                    Template(imgTemp, 3, 3, 1, 1, cfPrewittCW, 1);
                    break;

                case 4:     // 135度边缘
                    Template(imgTemp, 3, 3, 1, 1, cfPrewittCCW, 1);
                    break;

                default:
                    // 参数错误
                    return false;
            };

            if (bGOnly)
            {
                // 仅输出梯度
                pTo.YUV_Y = (float[,])imgTemp.YUV_Y.Clone();
            }
            else
            {
                // 根据指定阈值进行阈值化
                if (bThre == 0)
                {
                    imgTemp.AutoThreshold(pTo);

                }
                else            // 自动阈值化
                {
                    imgTemp.Threshold(pTo, bThre);
                };

                if (bThinning)
                {
                    // 第一次反色：为边缘细化准备
                    pTo.LinTran(imgTemp, -1, 255);

                    // 边缘细化
                    imgTemp.Thining();

                    // 第二次反色：得到最终结果
                    imgTemp.LinTran(pTo, -1, 255);
                }
            }

            return true;
        }
        /**************************************************
         BOOL CImgProcess::LinTran(CImgProcess* pTo, double dFa, double dFb)

         功能：
             图像的线性变换方法

         参数：
             CImgProcess * pTo
                 输出CImgProcess对象的指针
             double dFa
                 线性变换斜率
             double dFb
                 线性变换截距

         返回值：
             BOOL类型，true为成功，false为失败
         ***************************************************/

        public bool LinTran(Imgproc pTo, double dFa, double dFb)
        {
            // 首先检查图像是否是8位灰度图像


            byte gray;      // 临时变量,存储当前光标像素的灰度值
            int target;     // 临时变量,存储当前光标像素的目标值

            for (int i = 0; i < biHeight; i++)
            {
                for (int j = 0; j < biWidth; j++)
                {
                    gray = GetGray(j, i);

                    target = (int)(dFa * gray + dFb);

                    if (target < 0) target = 0;
                    if (target > 255) target = 255;

                    // 写入目标图像
                    pTo.SetPixel(j, i, (byte)target);
                }
            }

            return true;
        }

        /******************* 
         void Thining( pTo)

          功能：
             细化
          注：
             只能处理2值图象

          参数：
             无

          返回值：
             无	
         *******************/

        public void Thining()
        {

            int nHeight = GetHeight();
            int nWidth = GetWidthPixel();

            //四个条件
            bool bCondition1;
            bool bCondition2;
            bool bCondition3;
            bool bCondition4;

            //5×5相邻区域像素值
            byte[,] neighbour = new byte[5, 5];

            int i, j;
            int m, n;

            bool bModified = true;


            while (bModified)
            {
                bModified = false;
                Imgproc pic = new Imgproc(); ;
                pic.InitPixels(255); //清空目标图像

                for (j = 2; j < nHeight - 2; j++)
                {
                    for (i = 2; i < nWidth - 2; i++)
                    {
                        bCondition1 = false;
                        bCondition2 = false;
                        bCondition3 = false;
                        bCondition4 = false;

                        byte data = GetGray(i, j);
                        if (data == 255)
                            continue;


                        // 获得当前点相邻的5×5区域内像素值，白色用0代表，黑色用1代表
                        for (m = 0; m < 5; m++)
                        {
                            for (n = 0; n < 5; n++)
                            {
                                if (GetGray(i + n - 2, j + m - 2) == 0)
                                {
                                    neighbour[m, n] = 1;
                                }
                                else
                                {
                                    neighbour[m, n] = 0;
                                }

                            }
                        }
                        //				neighbour[][]
                        //逐个判断条件。
                        //判断2<=NZ(P1)<=6
                        int nCount = neighbour[1, 1] + neighbour[1, 2] + neighbour[1, 3] + neighbour[2, 1] + neighbour[2, 3] + neighbour[3, 1] + neighbour[3, 2] + neighbour[3, 3];
                        if (nCount >= 2 && nCount <= 6)
                            bCondition1 = true;

                        //判断Z0(P1)=1
                        nCount = 0;
                        if (neighbour[1, 2] == 0 && neighbour[1, 1] == 1)
                            nCount++;
                        if (neighbour[1, 1] == 0 && neighbour[2, 1] == 1)
                            nCount++;
                        if (neighbour[2, 1] == 0 && neighbour[3, 1] == 1)
                            nCount++;
                        if (neighbour[3, 1] == 0 && neighbour[3, 2] == 1)
                            nCount++;
                        if (neighbour[3, 2] == 0 && neighbour[3, 3] == 1)
                            nCount++;
                        if (neighbour[3, 3] == 0 && neighbour[2, 3] == 1)
                            nCount++;
                        if (neighbour[2, 3] == 0 && neighbour[1, 3] == 1)
                            nCount++;
                        if (neighbour[1, 3] == 0 && neighbour[1, 2] == 1)
                            nCount++;
                        if (nCount == 1)
                            bCondition2 = true;

                        //判断P2*P4*P8=0 or Z0(p2)!=1
                        if (neighbour[1, 2] * neighbour[2, 1] * neighbour[2, 3] == 0)
                            bCondition3 = true;
                        else
                        {
                            nCount = 0;
                            if (neighbour[0, 2] == 0 && neighbour[0, 1] == 1)
                                nCount++;
                            if (neighbour[0, 1] == 0 && neighbour[1, 1] == 1)
                                nCount++;
                            if (neighbour[1, 1] == 0 && neighbour[2, 1] == 1)
                                nCount++;
                            if (neighbour[2, 1] == 0 && neighbour[2, 2] == 1)
                                nCount++;
                            if (neighbour[2, 2] == 0 && neighbour[2, 3] == 1)
                                nCount++;
                            if (neighbour[2, 3] == 0 && neighbour[1, 3] == 1)
                                nCount++;
                            if (neighbour[1, 3] == 0 && neighbour[0, 3] == 1)
                                nCount++;
                            if (neighbour[0, 3] == 0 && neighbour[0, 2] == 1)
                                nCount++;
                            if (nCount != 1)
                                bCondition3 = true;
                        }

                        //判断P2*P4*P6=0 or Z0(p4)!=1
                        if (neighbour[1, 2] * neighbour[2, 1] * neighbour[3, 2] == 0)
                            bCondition4 = true;
                        else
                        {
                            nCount = 0;
                            if (neighbour[1, 1] == 0 && neighbour[1, 0] == 1)
                                nCount++;
                            if (neighbour[1, 0] == 0 && neighbour[2, 0] == 1)
                                nCount++;
                            if (neighbour[2, 0] == 0 && neighbour[3, 0] == 1)
                                nCount++;
                            if (neighbour[3, 0] == 0 && neighbour[3, 1] == 1)
                                nCount++;
                            if (neighbour[3, 1] == 0 && neighbour[3, 2] == 1)
                                nCount++;
                            if (neighbour[3, 2] == 0 && neighbour[2, 2] == 1)
                                nCount++;
                            if (neighbour[2, 2] == 0 && neighbour[1, 2] == 1)
                                nCount++;
                            if (neighbour[1, 2] == 0 && neighbour[1, 1] == 1)
                                nCount++;
                            if (nCount != 1)
                                bCondition4 = true;
                        }

                        if (bCondition1 && bCondition2 && bCondition3 && bCondition4)
                        {
                            pic.SetPixel(i, j, 255);
                            bModified = true;
                        }
                        else
                        {
                            pic.SetPixel(i, j, 0);
                        }

                    } //for i
                } //for j

                // this = pic;
            }//while
        }

        /**************************************************
        public    bool EdgeCanny(Imgproc pTo, byte bThreL, byte bThreH, bool bThinning)

         功能：
             基于Canny算子的边缘检测

         参数：
             CImgProcess * pTo
                 指向输出图像的指针
             BYTE bThreL, BYTE bThreH
                 认定边缘的低阈值和高阈值
                 将任一设置为0则会被自动生成，生成高阈值时会自动覆盖低阈值
                 默认值均为0，即自动生成高低阈值
             BOOL bThinning
                 决定是否进行边缘细化，默认为true，即执行边缘细化

         返回值：
             布尔类型，true为成功，false为失败
         ***************************************************/

        public bool EdgeCanny(Imgproc pTo, byte bThreL, byte bThreH, bool bThinning)
        {


            int i, j;
            // 各方向梯度值
            /* Imgproc imgGH = this, imgGV = this, imgGCW = this, imgGCCW = this, imgGratitude = this;*/
            Imgproc imgGH = new Imgproc();
            Imgproc imgGV = new Imgproc();
            Imgproc imgGCW = new Imgproc();
            Imgproc imgGCCW = new Imgproc();
            Imgproc imgGratitude = new Imgproc();
            // 使用Prewitt模板计算各个方向上的梯度值

            EdgePrewitt(imgGH, 0, 1, false, true);
            EdgePrewitt(imgGV, 0, 2, false, true);
            EdgePrewitt(imgGCW, 0, 3, false, true);
            EdgePrewitt(imgGCCW, 0, 4, false, true);

            // 最大梯度方向
            byte[] pbDirection = new byte[GetHeight() * GetWidthByte()];

            //  memset(pbDirection, 0, GetHeight() * GetWidthByte() * sizeof(BYTE));

            // 寻找每点的最大梯度方向并写入对应的最大梯度值
            imgGratitude.InitPixels(0);
            for (i = 0; i < GetHeight(); i++)
            {
                for (j = 0; j < GetWidthPixel(); j++)
                {
                    byte gray = 0;

                    if (imgGH.GetGray(j, i) > gray)
                    {
                        gray = imgGH.GetGray(j, i);
                        pbDirection[i * GetWidthPixel() + j] = _EdgeH;
                        imgGratitude.SetPixel(j, i, gray);
                    }

                    if (imgGV.GetGray(j, i) > gray)
                    {
                        gray = imgGV.GetGray(j, i);
                        pbDirection[i * GetWidthPixel() + j] = _EdgeV;
                        imgGratitude.SetPixel(j, i, gray);
                    }

                    if (imgGCW.GetGray(j, i) > gray)
                    {
                        gray = imgGCW.GetGray(j, i);
                        pbDirection[i * GetWidthPixel() + j] = _EdgeCW;
                        imgGratitude.SetPixel(j, i, gray);
                    }

                    if (imgGCCW.GetGray(j, i) > gray)
                    {
                        gray = imgGCCW.GetGray(j, i);
                        pbDirection[i * GetWidthPixel() + j] = _EdgeCCW;
                        imgGratitude.SetPixel(j, i, gray);
                    }
                }
            }

            // 阈值化时重用前面的对象
            Imgproc pImgThreL = new Imgproc();
            Imgproc pImgThreH = new Imgproc();
            pImgThreL.YUV_Y = (float[,])imgGH.YUV_Y.Clone();
            pImgThreH.YUV_Y = (float[,])imgGV.YUV_Y.Clone();
            // 检查阈值参数，如未给出阈值则计算以取得最佳阈值
            if (bThreL > bThreH) return false;

            if (bThreH == 0)
            {
                const int nMinDiff = 20;


                bThreH = (byte)(1.2 * imgGratitude.DetectThreshold(100));
                bThreL = (byte)(0.4 * bThreH);

                if (nDiffGray < nMinDiff)

                    return false;
            }

            if (bThreL == 0)
            {
                bThreL = (byte)(0.4 * bThreH);
            }
            // 将最大梯度图像按高低值分别进行阈值化
            imgGratitude.Threshold(pImgThreL, bThreL);
            imgGratitude.Threshold(pImgThreH, bThreH);

            // 初始化目标图像
            pTo.InitPixels(0);

            // 根据低阈值图像在高阈值图像上进行边界修补
            for (i = 1; i < GetHeight() - 1; i++)
            {
                for (j = 1; j < GetWidthPixel() - 1; j++)
                {
                    if (pImgThreH.GetGray(j, i) != 0)
                    {
                        // 高阈值图像上发现点直接确定
                        pTo.SetPixel(j, i, 255);

                        // 搜索梯度最大方向上的邻域
                        switch (pbDirection[i * GetWidthPixel() + j])
                        {
                            case 1: // 水平方向
                                if (pImgThreL.GetGray(j + 1, i) != 0)
                                {
                                    pImgThreH.SetPixel(j + 1, i, 255);
                                }
                                if (pImgThreL.GetGray(j - 1, i) != 0)
                                {
                                    pImgThreH.SetPixel(j - 1, i, 255);
                                }
                                break;

                            case 2: // 垂直方向
                                if (pImgThreL.GetGray(j, i + 1) != 0)
                                {
                                    pImgThreH.SetPixel(j, i + 1, 255);
                                }
                                if (pImgThreL.GetGray(j, i - 1) != 0)
                                {
                                    pImgThreH.SetPixel(j, i - 1, 255);
                                }
                                break;

                            case 3: // 45度方向
                                if (pImgThreL.GetGray(j + 1, i - 1) != 0)
                                {
                                    pImgThreH.SetPixel(j + 1, i - 1, 255);
                                }
                                if (pImgThreL.GetGray(j - 1, i + 1) != 0)
                                {
                                    pImgThreH.SetPixel(j - 1, i + 1, 255);
                                }
                                break;

                            case 4: // 135度方向
                                if (pImgThreL.GetGray(j + 1, i + 1) != 0)
                                {
                                    pImgThreH.SetPixel(j + 1, i + 1, 255);
                                }
                                if (pImgThreL.GetGray(j - 1, i - 1) != 0)
                                {
                                    pImgThreH.SetPixel(j - 1, i - 1, 255);
                                }
                                break;
                        }
                    }//if
                }//for j
            }//for i

            if (bThinning)
            {

                // 第一次反色：为边缘细化准备
                pImgThreH.LinTran(pImgThreL, -1, 255);

                // 边缘细化
                pImgThreL.Thining();

                // 第二次反色：得到最终结果
                pImgThreL.LinTran(pTo, -1, 255);
                //*pTo = *pImgThreH;
            }
            else
            {
                pTo.YUV_Y = (float[,])pImgThreH.YUV_Y.Clone();
            }


            return true;
        }

        /******************* 
        void CImgProcess::Dilate(CImgProcess* pTo, int se[3][3])

         功能：
            3*3结构元素的二值图像膨胀运算
         注：
            只能处理2值图象

         参数：
            Image* pTo: 目标输出图像的 CImgProcess 指针
            se[3][3]: 3*3的结构元素，其数组元素的合法取值为: 
                1 --- 前景
               -1 --- 不关心

         返回值：
            无

        *******************/
        public void Dilate(Imgproc pTo, int[,] se)
        {

            int nHeight = GetHeight();
            int nWidth = GetWidthPixel();

            int i, j; //图像循环变量
            int k, l; //结构元素循环变量


            //计算se关于中心的对称集
            int nTmp;
            for (i = 0; i < 2; i++)
            {
                for (j = 0; j < 3 - i; j++)
                {
                    nTmp = se[i, j];
                    se[i, j] = se[2 - i, 2 - j];
                    se[2 - i, 2 - j] = nTmp;
                }
            }


            pTo.InitPixels(255); //清空目标输出图像
            int a;
            //逐行扫描图像，为防止访问越界，四周留出一个像素宽的空边
            for (i = 1; i < nHeight - 1; i++)
            {
                for (j = 1; j < nWidth - 1; j++)
                {
                    //由于使用的是3*3的结构元素，为防止越界，不处理最上和最下的两行像素以及最左和最右的两列像素

                    for (k = 0; k < 3; k++)
                    {
                        for (l = 0; l < 3; l++)
                        {
                            if (se[k, l] == -1) // 不关心
                                continue;

                            if (se[k, l] == 1)
                            {
                                a = GetGray(j - 1 + l, i - 1 + k);
                                if (GetGray(j - 1 + l, i - 1 + k) == 0)
                                {
                                    //原图中对应结构元素的局部区域有一点为1，就将目标图像对应于结构元素中心的像素置0

                                    pTo.SetPixel(j, i, 0);
                                    break;
                                }
                            }
                            else
                            {
                                //AfxMessageBox("结构元素含有非法值！请检查后重新设定。");
                                return;
                            }

                        }//for l
                    }//for k

                }// for j
            }// for i


        }
        public void Open(Imgproc pTo, int[,] se)
        {
            pTo.InitPixels(255);
            Imgproc PTO1 = new Imgproc();

            Erode(pTo, se);

            // *this = pTo;
            PTO1.YUV_Y = (float[,])pTo.YUV_Y.Clone();
            PTO1.Dilate(pTo, se);
        }

        /******************* 
       void CImgProcessProcessing::Erode(CImgProcess* pTo, int se[3][3])

        功能：
           3*3结构元素的二值图像腐蚀运算
        注：
           只能处理2值图象

        参数：
           ImgProcess* pTo: 目标输出图像的 CImgProcess 指针
           se[3][3]: 3*3的结构元素，其数组元素的合法取值为: 
               1 --- 前景
               0 --- 背景
              -1 --- 不关心	 
        返回值：
           无	
       *******************/

        public void Erode(Imgproc pTo, int[,] se)
        {

            int nHeight = GetHeight();
            int nWidth = GetWidthPixel();

            int i, j; //图像循环变量
            int k, l; //结构元素循环变量

            bool bMatch; //结构元素是否与局部图像匹配


            pTo.InitPixels(255); //清空目标输出图像


            //逐行扫描图像，为防止访问越界，四周留出一个像素宽的空边
            for (i = 1; i < nHeight - 1; i++)
            {
                for (j = 1; j < nWidth - 1; j++)
                {
                    //由于使用的是3*3的结构元素，为防止越界，不处理最上和最下的两行像素以及最左和最右的两列像素
                    bMatch = true;
                    for (k = 0; k < 3; k++)
                    {
                        for (l = 0; l < 3; l++)
                        {
                            if (se[k, l] == -1) //不关心
                                continue;

                            if (se[k, l] == 1) //前景
                            {
                                if (GetGray(j - 1 + l, i - 1 + k) != 0)
                                {
                                    bMatch = false;
                                    break;
                                }
                            }
                            else if (se[k, l] == 0) //背景
                            {
                                if (GetGray(j - 1 + l, i - 1 + k) != 255)
                                {
                                    bMatch = false;
                                    break;
                                }
                            }
                            else
                            {
                                //AfxMessageBox("结构元素含有非法值！请检查后重新设定。");
                                return;
                            }

                        }//for l
                    }//for k

                    if (bMatch)
                        pTo.SetPixel(j, i, 0);

                }// for j
            }// for i
        }

        public void TraceBoundary(Imgproc pTo)
        {
            pTo.InitPixels(255);//清空目标图像

            //  vector<POINT>().swap(BoundaryPOINT);  //释放内存
            List<Point> a = new List<Point>();
            BoundaryPOINT = a;
            int nHeight = GetHeight();
            int nWidth = GetWidthPixel();


            //循环变量
            int i;
            int j;

            //vector <vector<POINT>> BoundaryPOINTall;	
            //起始边界点与当前边界点
            Point ptStart = new Point();

            Point ptCur = new Point();


            //搜索方向数组，       {左下，  下，  右下，  右，   右上，  上，    左上，   左}
            int[,] Direction = { { -1, 1 }, { 0, 1 }, { 1, 1 }, { 1, 0 }, { 1, -1 }, { 0, -1 }, { -1, -1 }, { -1, 0 } };


            int nCurDirect = 0; //当前探查方向

            int xPos;
            int yPos;

            bool bAtStartPt; //为true表示探查刚刚时开始，为了区别ptCur == ptStart的两种情况（一种开始，一种结束）

            //算法不处理边界上的点，将图像的四周的一圈边界置白
            for (i = blindpoint; i < nHeight; i++)
            {
                SetPixel(0, i, (byte)Color.FromArgb(255, 255, 255).ToArgb());
                SetPixel(nWidth - 1, i, (byte)Color.FromArgb(255, 255, 255).ToArgb());
            }
            for (j = 0; j < nWidth; j++)
            {
                SetPixel(j, 0, (byte)Color.FromArgb(255, 255, 255).ToArgb());
                SetPixel(j, nHeight - 1, (byte)Color.FromArgb(255, 255, 255).ToArgb());
            }

            //逐行扫描
            for (i = blindpoint; i < nHeight; i++)
            {
                for (j = 0; j < nWidth; j++)
                {

                    if (GetGray(j, i) == 0)//找到最左上的第一个边界点
                    {

                        ptStart.X = j;
                        ptStart.Y = i;

                        ptCur = ptStart;
                        bAtStartPt = true;
                        while (((ptCur.X != ptStart.X) || (ptCur.Y != ptStart.Y)) || bAtStartPt)
                        {
                            bAtStartPt = false;

                            //下一个探查位置
                            xPos = ptCur.X + Direction[nCurDirect, 0];
                            yPos = ptCur.Y + Direction[nCurDirect, 1];
                            int nSearchTimes = 1;

                            while (GetGray(xPos, yPos) == 255)
                            {
                                nCurDirect++; //逆时针旋转45度
                                if (nCurDirect >= 8)
                                    nCurDirect -= 8;

                                xPos = ptCur.X + Direction[nCurDirect, 0];
                                yPos = ptCur.Y + Direction[nCurDirect, 1];

                                if (++nSearchTimes >= 8) //8邻域中都没有边界点，说明是孤立点
                                {
                                    xPos = ptCur.X;
                                    yPos = ptCur.Y;
                                    break;
                                }
                            }

                            //找到下一个边界点
                            ptCur.X = xPos;
                            ptCur.Y = yPos;
                            pTo.SetPixel(ptCur.X, ptCur.Y, (byte)Color.FromArgb(0, 0, 0).ToArgb()); //在新图像上标记边界


                            BoundaryPOINT.Add(ptCur);


                            nCurDirect -= 2; //将当前探查方向顺时针回转90度作为下一次的探查初始方向
                            if (nCurDirect < 0)
                                nCurDirect += 8;
                        }




                        return;
                    }// if
                }// for j
            }// for i


        }

        public void MedianFilter(Imgproc pTo, int nFilterH, int nFilterW, int nFilterMY, int nFilterMX)
        {
            pTo.InitPixels(0); //初始化目标图像

            int i, j, k, l;

            int nHeight = GetHeight();
            int nWidth = GetWidthPixel();

            int nGray;

            int[] pAryGray; //邻域像素数组
            pAryGray = new int[nFilterH * nFilterW];

            // 逐行扫描图像，进行中值滤波	
            for (i = nFilterMY; i < nHeight - nFilterH + nFilterMY + 1; i++)// 行(除去边缘几行)
            {
                for (j = nFilterMX; j < nWidth - nFilterW + nFilterMX + 1; j++)// 列(除去边缘几列)
                {
                    // 读取滤波器数组
                    for (k = 0; k < nFilterH; k++)
                    {
                        for (l = 0; l < nFilterW; l++)
                        {
                            //原图像第i + k - nFilterMY行，第j + l - nFilterMX列的像素值
                            nGray = GetGray(j + l - nFilterMX, i + k - nFilterMY);

                            // 保存象素值
                            pAryGray[k * nFilterW + l] = nGray;
                        }//l
                    }//k

                    nGray = GetMedianValue(pAryGray, nFilterH * nFilterW); //通过排序获取中值

                    pTo.SetPixel(j, i, (byte)Color.FromArgb(nGray, nGray, nGray).ToArgb()); //以中值作为响应			
                }//j
            }//i


        }

        /*******************
        int GetMedianValue(int * pAryGray, int nFilterLen)

        功能：采用冒泡法对数组进行排序，并返回数组元素的中值。

        参数:
           int * pAryGray：要排序提取中值的数组
           int nFilterLen：数组长度

        返回值:
           int 均值

       *******************/

        public int GetMedianValue(int[] pAryGray, int nFilterLen)
        {
            int i, j;
            int nMedianValue;
            int nTemp; //中间变量
            int sum;
            sum = 0;
            //排序
            /*for (j=0; j < nFilterLen - 1; j++)
            {
                for (i=0; i < nFilterLen - j - 1; i++)
                {
                    if (pAryGray[i] > pAryGray[i + 1])
                    {
                        // 交换位置
                        nTemp = pAryGray[i];
                        pAryGray[i] = pAryGray[i + 1];
                        pAryGray[i + 1] = nTemp;
                    }//if

                }//for i
            }//for j

            // 计算中值
            if ((nFilterLen & 1) > 0)
            {
                // 数组有奇数个元素，返回中间一个元素
                nMedianValue = pAryGray[(nFilterLen + 1) / 2];

            }
            else
            {
                // 数组有偶数个元素，返回中间两个元素平均值
                nMedianValue = (pAryGray[nFilterLen / 2] + pAryGray[nFilterLen / 2 + 1]) / 2;

            }
            */
            for (j = 0; j < nFilterLen - 1; j++)
            {
                sum = sum + pAryGray[j];
            }

            nMedianValue = sum / nFilterLen;
            // 返回中值
            return nMedianValue;
        }

        /**************************************************
BOOL CImgProcess::FreqGaussLPF(double * pdFilter, double dSigma)

功能：
    生成对应于输入图像的高斯低通滤镜

参数：
    double * pdFilter
        指向输出滤镜的指针
    double dSigma
        高斯滤波器的Sigma参数

返回值：
    BOOL类型，true为成功，false为失败
***************************************************/

        public bool FreqGaussLPF(double[] pdFilter, double dSigma)
        {

            // 计算滤镜大小
            long w = GetFreqWidth();
            long h = GetFreqHeight();

            // 滤镜产生过程
            for (int i = 0; i < h; i++)
            {
                for (int j = 0; j < w; j++)
                {
                    // 先生成原点在中心的滤镜，以简化操作。否则需要分别生成滤镜的四个部分
                    // 在写入时对滤镜进行必要处理，按照MATLAB函数ifftshift的原则平移
                    pdFilter[(i < h / 2 ? i + h / 2 : i - h / 2) * w + (j < w / 2 ? j + w / 2 : j - w / 2)] =
                        Math.Exp(-(Math.Pow((double)(i - h / 2), 2) + Math.Pow((double)(j - w / 2), 2)) / 2 / Math.Pow(dSigma, 2));
                }
            }

            return true;
        }





        /**************************************************
        BOOL CImgProcess::FreqFilt(CImgProcess * pTo, double * pdFilter, BYTE bFillColor)

        功能：
            执行频域滤波操作。请首先使用相应的滤镜生成函数生成dFilter滤镜。

        参数：
            CImgProcess * pTo
                指向输出图像的指针
            double * pdFilter
                给定的频域滤镜
            BYTE bFillColor
                用来补齐原图像使用的颜色，默认为255（白色）。
                建议与图像右侧和底部边缘附近的颜色尽量保持一致。

        返回值：
            BOOL类型，true为成功，false为失败
        ***************************************************/

        public bool FreqFilt(Imgproc pTo, double[] pdFilter, byte bFillColor)
        {


            // 计算滤镜大小
            long w = GetFreqWidth();
            long h = GetFreqHeight();
            long datanum = w * h;
            // 定义临时频域图像（逐行连续存储）
            Complex[] cdFreqImg = new Complex[((int)datanum)];

            // 首先对原图像进行傅立叶变换
            FFT2(null, true, cdFreqImg, bFillColor);

            // 然后执行核心滤波操作，将频域图像和滤镜逐元素相乘
            for (int i = 0; i < w * h; i++)
            {
                cdFreqImg[i] = 0.5 + 0.75 * cdFreqImg[i] * pdFilter[i];
            }

            // 最后将滤波结果进行傅立叶反变换
            IFFT2(pTo, cdFreqImg, w, h, GetWidthPixel(), GetHeight());

            // 由于动态范围问题，如果原图像存在较明显的灰度分界，
            // 不能完全保证滤波结果在灰度层次上与原图像保持类同，
            // 因此可能需要对输出图像再进行点运算操作。

            // 删除临时频域图像
            cdFreqImg = null;

            return true;
        }



        /**************************************************
        BOOL CImgProcess::FFT2(CImgProcess * pTo, BOOL bExpand, complex<double> * pOutput, BYTE bFillColor)
        功能：
            二维快速傅立叶变换

        参数：
            CImgProcess * pTo
                指向输出图像的指针，设置为NULL则不输出图像
            BOOL bExpand
                指定使用何种方法将图像高宽整定到2的整数幂：
                若设置为true，则使用指定颜色扩大图像；
                若设置为false，则从右侧和底部裁剪图像。
                默认值取false，即裁剪图像。
            complex<double> * pOutput
                指向原始输出数组的指针，默认不输出原始数据，即默认为NULL
            BYTE bFillColor
                当bExpand被设置为true时，这个参数指定使用何种颜色扩大图像；
                当bExpand被设置为false时，这个参数被忽略。默认值为255（白色）。

        返回值：
            BOOL类型，true为成功，false为失败
        ***************************************************/

        public bool FFT2(Imgproc pTo, bool bExpand, Complex[] pOutput, byte bFillColor)
        {

            // 中间变量
            double dTemp;

            // 循环变量
            int i;
            int j;

            // FFT2的宽度和高度（2的整数次方）
            int w;
            int h;

            int wp;
            int hp;

            // 赋初值
            w = 1;
            h = 1;
            wp = 0;
            hp = 0;

            // 计算进行傅立叶变换的宽度和高度（2的整数次方）
            while (w * 2 <= GetWidthPixel())
            {
                w *= 2;
                wp++;
            }

            while (h * 2 <= GetHeight())
            {
                h *= 2;
                hp++;
            }

            // 检查bExpand参数
            if ((bExpand) && (w != GetWidthPixel()) && (h != GetHeight()))
            {
                w *= 2; wp++;
                h *= 2; hp++;
            }
            long datanum = w * h;
            // 分配内存
            Complex[] TD = new Complex[(int)datanum];
            Complex[] FD = new Complex[(int)datanum];
            Complex[] TDw = new Complex[(int)w + 1];
            Complex[] FDw = new Complex[(int)w + 1];
            Complex[] TDh = new Complex[(int)h + 1];
            Complex[] FDh = new Complex[(int)h + 1];
            Complex[] tempw = new Complex[(int)w + 1];
            Complex[] temph = new Complex[(int)h + 1];
            // 垂直方向
            for (i = 0; i < h; i++)
            {
                // 水平方向
                for (j = 0; j < w; j++)
                {
                    // 给时域赋值
                    if (bExpand)
                    {
                        if ((j < GetWidthPixel()) && (i < GetHeight()))
                        {

                            TD[j + w * i] = new Complex(GetGray(j, i), 0);
                        }
                        else
                        {
                            // 超出原图像范围的使用给定颜色填充
                            // TD[j + w * i] = new Complex(bFillColor, 0);
                            TD[j + w * i] = new Complex(bFillColor, 0);
                        }
                    }
                    else
                    {
                        // TD[j + w * i] =new Complex(GetGray(j, i), 0);
                        TD[j + w * i] = new Complex(GetGray(j, i), 0);
                    }
                }
            }



            for (i = 0; i < h; i++)
            {
                FDw = (Complex[])tempw.Clone();
                TDw = (Complex[])tempw.Clone(); ;
                // 对y方向进行快速反傅立叶变换
                for (j = 0; j < w; j++)
                {
                    TDw[j] = TD[w * i + j];
                }
                FFT(TDw, FDw, wp);
                for (j = 0; j < w; j++)
                {
                    FD[i * w + j] = FDw[j];
                }

            }

            // 对y方向进行快速傅立叶变换
            //   FFT(&TD[w * i], &FD[w * i], wp);


            // 保存变换结果
            for (i = 0; i < h; i++)
            {
                for (j = 0; j < w; j++)
                {
                    TD[i + h * j] = FD[j + w * i];
                }
            }


            // 对x方向进行快速傅立叶变换

            for (i = 0; i < w; i++)
            {
                FDh = (Complex[])temph.Clone(); ;
                TDh = (Complex[])temph.Clone(); ;
                // 对x方向进行快速反傅立叶变换
                for (j = 0; j < h; j++)
                {
                    TDh[j] = TD[i * h + j];
                }
                FFT(TDh, FDh, hp);
                for (j = 0; j < h; j++)
                {
                    FD[i * h + j] = FDh[j];
                }
            }



            // 更新输出矩阵
            if (pOutput != null)
            {
                // 垂直方向
                for (i = 0; i < h; i++)
                {
                    // 水平方向
                    for (j = 0; j < w; j++)
                    {
                        pOutput[i * w + j] = FD[j * h + i];
                    }
                }
            }

            // 更新输出图像
            if (pTo != null)
            {
                // 重设输出图像大小
                pTo.ImResize(h, w);

                // 寻找幅度谱对数变换的最大值与最小值，为优化幅度谱显示输出做准备
                // 幅度谱对数变换后的最大值和最小值分别定义如下
                double dMax = 0, dMin = 1E+006;

                for (i = 0; i < h; i++)
                {
                    for (j = 0; j < w; j++)
                    {
                        // 计算幅度谱
                        dTemp = Math.Sqrt(FD[j * h + i].Real * FD[j * h + i].Real +
                                     FD[j * h + i].Imaginary * FD[j * h + i].Imaginary) / 100;

                        // 对数变换
                        dTemp = Math.Log(1 + dTemp);

                        // 寻找最大和最小值
                        dMax = Math.Max(dMax, dTemp);
                        dMin = Math.Min(dMin, dTemp);
                    }
                }

                for (i = 0; i < h; i++)
                {
                    for (j = 0; j < w; j++)
                    {
                        // 计算幅度谱
                        dTemp = Math.Sqrt(FD[j * h + i].Real * FD[j * h + i].Real +
                                     FD[j * h + i].Imaginary * FD[j * h + i].Imaginary) / 100;

                        // 对数变换
                        dTemp = Math.Log(1 + dTemp);

                        // 改变动态范围并归一化到0~255
                        dTemp = (dTemp - dMin) / (dMax - dMin) * 255;

                        // 更新目标图像
                        // 此处不直接取j和i，是为了将变换后的原点移到中心
                        pTo.SetPixel((j < w / 2 ? j + w / 2 : j - w / 2), (i < h / 2 ? i + h / 2 : i - h / 2), (byte)Color.FromArgb((int)dTemp, (int)dTemp, (int)dTemp).ToArgb());
                    }
                }
            }

            // 删除临时变量
            TD = null;
            FD = null;

            return true;
        }




        /**************************************************
        BOOL CImgProcess::IFFT2(CImgProcess * pTo, complex<double> * pInput, long lWidth, long lHeight, long lOutW, long lOutH)

        功能：
            二维快速反傅立叶变换

        参数：
            CImgProcess * pTo
                指向输出图像的指针
            complex<double> * pInput
                指向输入数组的指针
            long lWidth
                输入数组中需要进行反傅立叶变换的宽度
            long lHeight
                输入数组中需要进行反傅立叶变换的高度
            long lOutW
                指定输出图像的宽度，可以省略，默认与输入数组宽度相同
            long lOutH
                指定输出图像的高度，可以省略，默认与输入数组高度相同
        返回值：
            BOOL类型，true为成功，false为失败
        ***************************************************/

        public bool IFFT2(Imgproc pTo, Complex[] pInput, long lWidth, long lHeight, long lOutW, long lOutH)
        {


            // 中间变量
            double dTemp;

            // 循环变量
            int i;
            int j;

            // IFFT2的宽度和高度（2的整数次方）
            int w;
            int h;

            int wp;
            int hp;

            // 赋初值
            w = 1;
            h = 1;
            wp = 0;
            hp = 0;

            // 输出图像的高宽
            if (lOutH == 0) lOutH = lHeight;
            if (lOutW == 0) lOutW = lWidth;

            // 计算进行反傅立叶变换的宽度和高度（2的整数次方）
            while (w * 2 <= lWidth)
            {
                w *= 2;
                wp++;
            }

            while (h * 2 <= lHeight)
            {
                h *= 2;
                hp++;
            }

            // 分配内存
            Complex[] TD = new Complex[(int)(w * h)];
            Complex[] FD = new Complex[(int)(w * h)];
            Complex[] TDw = new Complex[((int)(w))];
            Complex[] FDw = new Complex[(int)(w)];
            Complex[] TDh = new Complex[(int)(h)];
            Complex[] FDh = new Complex[(int)(h)];
            Complex[] tempw = new Complex[((int)(w))];
            Complex[] temph = new Complex[((int)(h))];
            // 设定输出图像大小
            pTo.ImResize((int)lOutH, (int)lOutW);

            // 垂直方向
            for (i = 0; i < h; i++)
            {
                // 水平方向
                for (j = 0; j < w; j++)
                {
                    // 给频域赋值
                    FD[j + w * i] = pInput[j + w * i];
                }
            }



            for (i = 0; i < h; i++)
            {
                FDw = (Complex[])tempw.Clone(); ;
                TDw = (Complex[])tempw.Clone(); ;
                // 对y方向进行快速反傅立叶变换
                for (j = 0; j < w; j++)
                {
                    FDw[j] = FD[w * i + j];
                }
                IFFT(FDw, TDw, wp);
                for (j = 0; j < w; j++)
                {
                    TD[w * i + j] = TDw[j];
                }

            }



            // 保存变换结果
            // 垂直方向
            for (i = 0; i < h; i++)
            {
                // 水平方向
                for (j = 0; j < w; j++)
                {
                    FD[i + h * j] = TD[j + w * i];
                }
            }
            for (i = 0; i < w; i++)
            {
                FDh = (Complex[])temph.Clone(); ;
                TDh = (Complex[])temph.Clone(); ;
                // 对y方向进行快速反傅立叶变换
                for (j = 0; j < h; j++)
                {
                    FDh[j] = FD[h * i + j];
                }
                IFFT(FDh, TDh, wp);
                for (j = 0; j < h; j++)
                {
                    TD[h * i + j] = TDh[j];
                }

            }



            // 寻找反变换结果对数变换的最大值与最小值，为优化显示输出做准备
            // 对最大值和最小值分别定义如下
            double dMax = 0, dMin = 1E+006;

            for (i = 0; i < lOutH; i++)
            {
                for (j = 0; j < lOutW; j++)
                {
                    dTemp = TD[j * h + i].Real;

                    // 寻找最大和最小值
                    dMax = Math.Max(dMax, dTemp);
                    dMin = Math.Min(dMin, dTemp);
                }
            }

            // 行
            for (i = 0; i < lOutH; i++)
            {
                // 列
                for (j = 0; j < lOutW; j++)
                {
                    dTemp = TD[j * h + i].Real;

                    // 改变动态范围并归一化到0~255
                    dTemp = (dTemp - dMin) / (dMax - dMin) * 255;

                    // 更新目标图像
                    pTo.SetPixel(j, i, (byte)Color.FromArgb((int)dTemp, (int)dTemp, (int)dTemp).ToArgb());
                }
            }

            // 删除临时变量
            TD = null;
            FD = null;

            return true;
        }




        // FFT和IFFT

        /**************************************************
        void CImgProcess::FFT(complex<double> * TD, complex<double> * FD, int r)

        功能：
            一维快速傅立叶变换

        参数：
            complex<double> * TD
                指向时域数组的指针
            complex<double> * FD
                指向频域数组的指针
            r
                2的幂数，即迭代次数
        返回值：
            无
        ***************************************************/
        public void FFT(Complex[] TD, Complex[] FD, int r)
        {
            // 傅立叶变换点数
            long count;

            // 循环变量
            int i, j, k;

            // 中间变量
            int bfsize, p;

            // 角度
            double angle;

            Complex[] W, X1, X2, X;

            // 计算傅立叶变换点数
            count = 1 << r;

            // 分配运算所需存储器
            W = new Complex[((int)count / 2)];
            X1 = new Complex[((int)count)];
            X2 = new Complex[((int)count)];

            // 计算加权系数
            for (i = 0; i < count / 2; i++)
            {
                angle = -i * PI * 2 / count;
                W[i] = new Complex(Math.Cos(angle), Math.Sin(angle));
            }

            // 将时域点写入X1
            //    memcpy(X1, TD, sizeof(complex<double>) * count);
            X1 = TD;

            // 采用蝶形算法进行快速傅立叶变换
            for (k = 0; k < r; k++)
            {
                for (j = 0; j < 1 << k; j++)
                {
                    bfsize = 1 << (r - k);
                    for (i = 0; i < bfsize / 2; i++)
                    {
                        p = j * bfsize;
                        X2[i + p] = X1[i + p] + X1[i + p + bfsize / 2];
                        X2[i + p + bfsize / 2] = (X1[i + p] - X1[i + p + bfsize / 2]) * W[i * (1 << k)];
                    }
                }
                X = X1;
                X1 = X2;
                X2 = X;
            }

            // 重新排序
            for (j = 0; j < count; j++)
            {
                p = 0;
                for (i = 0; i < r; i++)
                {
                    if ((j & (1 << i)) != 0)
                    {
                        p += 1 << (r - i - 1);
                    }
                }
                FD[j] = X1[p];
            }

            // 释放内存
            W = null;
            X1 = null;
            X2 = null;

        }

        /**************************************************
        void CImgProcess::IFFT(complex<double> * FD, complex<double> * TD, int r)

        功能：
            一维快速傅立叶反变换

        参数：
            complex<double> * FD
                指向频域数组的指针
            complex<double> * TD
                指向时域数组的指针
            r
                2的幂数，即迭代次数
        返回值：
         * 
            无
        ***************************************************/
        public void IFFT(Complex[] FD, Complex[] TD, int r)
        {
            // 傅立叶变换点数
            long count;

            // 循环变量
            int i;

            Complex[] X;

            // 计算傅立叶变换点数
            count = 1 << r;

            // 分配运算所需存储器
            X = new Complex[((int)count)];

            // 将频域点写入X
            //  memcpy(X, FD, sizeof(complex<double>) * count);
            X = FD;

            // 求共轭
            for (i = 0; i < count; i++)
            {
                X[i] = new Complex(X[i].Real, -X[i].Imaginary);
            }

            // 调用快速傅立叶变换
            FFT(X, TD, r);

            // 求时域点的共轭
            for (i = 0; i < count; i++)
            {
                TD[i] = new Complex(TD[i].Real / count, -TD[i].Imaginary / count);
            }

            // 释放内存
            X = null;
        }




        /**************************************************
        void CImg::ImResize(int nHeight, int nWidth)

        功能：
            用给定的大小重新初始化CImg对象

        限制：
            CImg对象必须已经包含有效的图像数据，否则将出错

        参数：
            int nHeight
                重新初始化成的宽度
            int nWidth
                重新初始化成的高度
        返回值：
            无
        ***************************************************/
        public void ImResize(int nHeight, int nWidth)
        {
            int i; //循环变量
                   //释放图像数据空间

            YUV_Y = null;


            //更新信息头中的相应内容
            biHeight = nHeight; //更新高度
            biWidth = nWidth; //更新宽度

            //重新分配数据空间
            YUV_Y = new float[nWidth, nHeight];
        }


        /**************************************************
        BOOL CImgProcess::FreqGaussHPF(double * pdFilter, double dSigma)

        功能：
            生成对应于输入图像的高斯高通滤镜

        参数：
            double * pdFilter
                指向输出滤镜的指针
            double dSigma
                高斯滤波器的Sigma参数

        返回值：
            BOOL类型，true为成功，false为失败
        ***************************************************/

        public bool FreqGaussHPF(double[] pdFilter, double dSigma)
        {

            // 计算滤镜大小
            long w = GetFreqWidth();
            long h = GetFreqHeight();

            // 滤镜产生过程
            for (int i = 0; i < h; i++)
            {
                for (int j = 0; j < w; j++)
                {
                    // 先生成原点在中心的滤镜，以简化操作。否则需要分别生成滤镜的四个部分
                    // 在写入时对滤镜进行必要处理，按照MATLAB函数ifftshift的原则平移
                    pdFilter[(i < h / 2 ? i + h / 2 : i - h / 2) * w + (j < w / 2 ? j + w / 2 : j - w / 2)] =
                        1 - Math.Exp(-(Math.Pow((double)(i - h / 2), 2) + Math.Pow((double)(j - w / 2), 2)) / 2 / Math.Pow(dSigma, 2));
                }
            }

            return true;
        }


        /**************************************************
        BOOL CImgProcess::Histeq(CImgProcess * pTo)

        功能：
            图像的灰度直方图均衡化方法

        参数：
            CImgProcess * pTo
                输出CImgProcess对象的指针

        返回值：
            BOOL类型，true为成功，false为失败
        ***************************************************/

        public bool Histeq(Imgproc pTo)
        {



            byte gray;          // 临时变量,存储当前光标像素的灰度值
            int target;         // 临时变量,存储当前光标像素的目标值

            double[] pdHist = new double[256];  //临时变量,存储灰度直方图

            double dTemp;       // 临时变量,存储累加的直方图数据

            this.GenHist(pdHist, 256);

            for (int i = 0; i < biHeight; i++)
            {
                for (int j = 0; j < biWidth; j++)
                {
                    dTemp = 0;

                    gray = GetGray(j, i);

                    for (byte k = 0; k < gray; k++)
                    {
                        dTemp += pdHist[k];
                    };

                    target = (int)(255 * dTemp);

                    if (target < 0) target = 0;
                    if (target > 255) target = 255;

                    // 写入目标图像
                    pTo.SetPixel(j, i, (byte)Color.FromArgb(target, target, target).ToArgb());
                }
            };

            return true;
        }
        /**************************************************
        BOOL CImgProcess::GenHist(double * pdHist, int n)

        功能：
            生成图像的灰度直方图

        参数：
            double * pdHist
                输出的灰度直方图数组
            BYTE n
                灰度直方图的灰度级数（段数）
        返回值：
            BOOL类型，true为成功，false为失败
        ***************************************************/

        public bool GenHist(double[] pdHist, int n)
        {

            // 检查n范围
            if ((n <= 0) || (n > 256)) return false;

            // 计算分段因子
            double dDivider;
            pdHist = new double[n * sizeof(double)];
            //  memset(pdHist, 0, n * sizeof(double));
            dDivider = 256.0 / (double)n;

            byte bGray; // 临时变量,存储当前光标像素的灰度值
            for (int i = 0; i < biHeight; i++)
            {
                for (int j = 0; j < biWidth; j++)
                {
                    bGray = GetGray(j, i);
                    pdHist[(int)(bGray / dDivider)]++;  // 指定的灰度区间自加
                }
            };

            int square = biWidth * biHeight;

            for (int k = 0; k < n; k++)
            {
                pdHist[k] = pdHist[k] / square;
            }

            return true;
        }


        /*******************
        void CImgProcess::EnhanceFilter(CImgProcess *pTo, double dProportion,
                                 int nTempH, int nTempW, 
                                 int nTempMY, int nTempMX, FLOAT *pfArray, FLOAT fCoef)

        功能：高提升滤波

        参数：
            CImgProcess* pTo：输出图像的 CImgProcess 指针
            double dProportion：高提升滤波中原图像的混合比例
            int   nTempH：模板的高度
            int   nTempW： 模板的宽度
            int   nTempMY：模板的中心元素Y坐标 ( < iTempH - 1)
            int   nTempMX：模板的中心元素X坐标 ( < iTempW - 1)
            FLOAT * fpArray：指向模板数组的指针
            FLOAT fCoef：模板系数

        返回值:
            无
        *******************/
        public void EnhanceFilter(Imgproc pTo, double dProportion,
                                  int nTempH, int nTempW,
                                  int nTempMY, int nTempMX, float[] pfArray, float fCoef)
        {
            int i, j;
            int nHeight = GetHeight();
            int nWidth = GetWidthPixel();

            pTo.YUV_Y = (float[,])this.YUV_Y.Clone(); //目标图像初始化

            //GrayMat暂存按比例叠加图像（不能在CImg类对象中直接进行像素相加，因为相加的结果可能超出范围[0,255]）
            List<List<int>> GrayMat = new List<List<int>>();
            List<int> vecRow = new List<int>(nWidth); //GrayMat中的一行（初始化为0）
            for (i = 0; i < nHeight; i++)
            {
                GrayMat.Add(vecRow);
            }

            //锐化图像，输出带符号响应，并与原图像按比例叠加			
            for (i = nTempMY; i < GetHeight() - (nTempH - nTempMY) + 1; i++)
            {
                for (j = nTempMX; j < GetWidthPixel() - (nTempW - nTempMX) + 1; j++)
                {
                    // (j,i)为中心点
                    float fResult = 0;
                    for (int k = 0; k < nTempH; k++)
                    {
                        for (int l = 0; l < nTempW; l++)
                        {
                            //计算加权和
                            fResult += GetGray(j + l - nTempMX, i + k - nTempMY) * pfArray[k * nTempW + l];
                        }
                    }

                    // 乘以系数
                    fResult *= fCoef;

                    //限制响应值范围
                    if (fResult > 255)
                        fResult = 255;
                    if (fResult < -255)
                        fResult = -255;

                    GrayMat[i][j] = (int)(dProportion * GetGray(j, i) + fResult + 0.5);//求和，结果四舍五入
                }//for j
            }//for i



            int nMax = 0;//最大灰度和值
            int nMin = 65535; //最小灰度和值

            //统计最大、最小值
            for (i = nTempMY; i < GetHeight() - (nTempH - nTempMY) + 1; i++)
            {
                for (j = nTempMX; j < GetWidthPixel() - (nTempW - nTempMX) + 1; j++)
                {
                    if (GrayMat[i][j] > nMax)
                        nMax = GrayMat[i][j];
                    if (GrayMat[i][j] < nMin)
                        nMin = GrayMat[i][j];
                }// j
            }// i

            //将GrayMat的取值范围重新归一化到[0, 255]
            int nSpan = nMax - nMin;

            for (i = nTempMY; i < GetHeight() - (nTempH - nTempMY) + 1; i++)
            {
                for (j = nTempMX; j < GetWidthPixel() - (nTempW - nTempMX) + 1; j++)
                {
                    byte bt;
                    if (nSpan > 0)
                        bt = (byte)((GrayMat[i][j] - nMin) * 255 / nSpan);
                    else if (GrayMat[i][j] <= 255)
                        bt = (byte)GrayMat[i][j];
                    else
                        bt = 255;

                    pTo.SetPixel(j, i, (byte)Color.FromArgb(bt, bt, bt).ToArgb());

                }// for j
            }// for i
        }




    }
}
