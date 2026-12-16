using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;
using System.IO;

namespace AlgorithmEx.Model
{
    public class PBLproc
    {
        static public bool cloudflagglobe;
        //初始化静态变量参数
        public void initialize(int hhight, int wwidth, int bitcount, int Bblindpoint, int cloudblind)
        {
            Imgproc.hight = hhight;
            Imgproc.weight = wwidth;
            Imgproc.blindpoint = Bblindpoint;
            Imgproc.biHeight = hhight;
            Imgproc.biWidth = wwidth;
            Imgproc.biBitCount = bitcount;
            Imgproc.cloudminiposition = cloudblind;
        }
        float GETPRRMAX(float[,] PRR)
        {
            float prrmax = PRR[0, 0];
            for (int i = 0; i < PRR.GetLength(0); i++)
            {
                for (int j = Imgproc.blindpoint; j < PRR.GetLength(1); j++)
                {

                    if (prrmax < PRR[i, j])
                    {
                        prrmax = PRR[i, j];//消去prr数据的负数
                    }

                }

            }
            return prrmax;
        }
        float GETPRRMIN(float[,] PRR)
        {
            float prrmin = PRR[0, 0];
            for (int i = 0; i < PRR.GetLength(0); i++)
            {
                for (int j = Imgproc.blindpoint; j < PRR.GetLength(1); j++)
                {

                    if (prrmin > PRR[i, j])
                    {
                        prrmin = PRR[i, j];//消去prr数据的负数
                    }

                }

            }
            return prrmin;
        }
        //归一化PRR原始数据，约定到0~255，其中k为比例参数
        public float[,] PRRTOGRAY(float[,] PRR, float K)
        {
            float[,] PRRorg = (float[,])PRR.Clone();
            float[,] PRRGray = new float[PRRorg.GetLength(0), PRRorg.GetLength(1)];
            float prr_min = GETPRRMIN(PRRorg);
            float prr_max = GETPRRMAX(PRRorg);
            prr_min = 0;
            for (int i = 0; i < PRRorg.GetLength(0); i++)
            {
                for (int j = 0; j < PRRorg.GetLength(1); j++)
                {
                    PRRGray[i, j] = (int)((PRRorg[i, j]) * (255 / (K * (prr_max - prr_min))) + 0.5);
                }
            }

            for (int i = 0; i < PRRorg.GetLength(0); i++)
            {
                for (int j = 0; j < PRRorg.GetLength(1); j++)
                {

                    if (PRRGray[i, j] > 255)
                    {
                        PRRGray[i, j] = 255;
                    }
                    if (PRRGray[i, j] < 0)
                    {
                        PRRGray[i, j] = 0;
                    }

                }
            }



            return PRRGray;
        }


        public Imgproc Gaussian_hight_PBL(Imgproc pto, double sigema)
        {
            double m_dSigma = sigema;
            // 输出的临时对象
            Imgproc imgOutput = new Imgproc();
            Imgproc imgInput = new Imgproc();
            imgInput.YUV_Y = (float[,])pto.YUV_Y.Clone();
            // imgOutput->YUV_Y= EffectiveDatamm;

            // 计算需要生成滤镜的大小
            long ww = imgInput.GetFreqWidth(true);
            long hh = imgInput.GetFreqHeight(true);

            // 生成频域滤镜
            double[] pdFreqFilt = new double[ww * hh];
            imgInput.FreqGaussHPF(pdFreqFilt, m_dSigma);

            //　应用滤镜
            imgInput.FreqFilt(imgOutput, pdFreqFilt, 255);

            return imgOutput;
        }
        public Imgproc Canny_PBL(Imgproc pto)
        {
            // 输出的临时对象
            Imgproc imgOutput = new Imgproc();
            Imgproc imgInput = new Imgproc();
            imgInput.YUV_Y = (float[,])pto.YUV_Y.Clone();
            imgInput.EdgeCanny(imgOutput, 0, 0, false);
            return imgOutput;

        }

        public Imgproc AutoThreshold_PBL(Imgproc pto)
        {
            // 输出的临时对象
            Imgproc imgOutput = new Imgproc();
            Imgproc imgInput = new Imgproc();
            imgInput.YUV_Y = (float[,])pto.YUV_Y.Clone();
            imgInput.AutoThreshold(imgOutput);
            return imgOutput;

        }
        public Imgproc MedianFilter_PBL(Imgproc pto)
        {

            int h, w, hmed, wmed;
            h = 3;
            w = 9;
            hmed = 1;
            wmed = 3;
            // 输出的临时对象
            Imgproc imgOutput = new Imgproc();
            Imgproc imgInput = new Imgproc();
            imgInput.YUV_Y = (float[,])pto.YUV_Y.Clone();
            imgInput.MedianFilter(imgOutput, h, w, hmed, wmed);
            for (int i = 0; i < wmed; i++)
            {

                for (int j = Imgproc.blindpoint; j < Imgproc.biHeight - 1; j++)
                {
                    imgOutput.YUV_Y[i, j] = pto.YUV_Y[i, j];
                }
            }

            for (int i = Imgproc.weight - wmed; i < Imgproc.weight; i++)
            {

                for (int j = Imgproc.blindpoint; j < Imgproc.biHeight - 1; j++)
                {


                    imgOutput.YUV_Y[i, j] = pto.YUV_Y[i, j];



                }
            }


            for (int i = wmed; i < Imgproc.weight - 2 * wmed; i++)
            {

                for (int j = Imgproc.blindpoint; j < Imgproc.blindpoint + hmed; j++)
                {


                    imgOutput.YUV_Y[i, j] = pto.YUV_Y[i, j];




                }
            }

            for (int i = wmed; i < Imgproc.weight - 2 * wmed; i++)
            {

                for (int j = Imgproc.biHeight - Imgproc.blindpoint - hmed; j < Imgproc.biHeight; j++)
                {


                    imgOutput.YUV_Y[i, j] = pto.YUV_Y[i, j];


                }
            }


            return imgOutput;

        }

        public Imgproc Dilate_PBL(Imgproc pto)
        {

            int[,] se = new int[3, 3]; //3*3结构元素
            se[0, 0] = 1;
            se[0, 1] = 1;
            se[0, 2] = 1;
            se[1, 0] = 1;
            se[1, 1] = 1;
            se[1, 2] = 1;
            se[2, 0] = 1;
            se[2, 1] = 1;
            se[2, 2] = 1;
            Imgproc imgOutput = new Imgproc();
            Imgproc imgInput = new Imgproc();
            imgInput.YUV_Y = (float[,])pto.YUV_Y.Clone();
            imgInput.Dilate(imgOutput, se);
            return imgOutput;
        }
        public Imgproc Erode_PBL(Imgproc pto)
        {

            int[,] se = new int[3, 3]; //3*3结构元素
            se[0, 0] = 1;
            se[0, 1] = 1;
            se[0, 2] = 1;
            se[1, 0] = 1;
            se[1, 1] = 1;
            se[1, 2] = 1;
            se[2, 0] = 1;
            se[2, 1] = 1;
            se[2, 2] = 1;
            Imgproc imgOutput = new Imgproc();
            Imgproc imgInput = new Imgproc();
            imgInput.YUV_Y = (float[,])pto.YUV_Y.Clone();
            imgInput.Erode(imgOutput, se);
            return imgOutput;
        }
        public Imgproc Open_PBL(Imgproc pto)
        {

            int[,] se = new int[3, 3]; //3*3结构元素
            se[0, 0] = 1;
            se[0, 1] = 1;
            se[0, 2] = 1;
            se[1, 0] = 1;
            se[1, 1] = 1;
            se[1, 2] = 1;
            se[2, 0] = 1;
            se[2, 1] = 1;
            se[2, 2] = 1;
            Imgproc imgOutput = new Imgproc();
            Imgproc imgInput = new Imgproc();
            imgInput.YUV_Y = (float[,])pto.YUV_Y.Clone();
            imgInput.Open(imgOutput, se);
            return imgOutput;
        }
        public Imgproc LinTran_PBL(Imgproc pto)
        {


            Imgproc imgOutput = new Imgproc();
            Imgproc imgInput = new Imgproc();
            imgInput.YUV_Y = (float[,])pto.YUV_Y.Clone();
            imgInput.LinTran(imgOutput, -1, 255);
            return imgOutput;
        }
        public Imgproc TraceBoundary_PBL(Imgproc pto)
        {
            Imgproc imgOutput = new Imgproc();
            Imgproc imgInput = new Imgproc();
            imgInput.YUV_Y = (float[,])pto.YUV_Y.Clone();
            imgInput.TraceBoundary(imgOutput);
            return imgOutput;
        }
        //判断是否有云
        public bool IsCloud(Imgproc pto, Imgproc imgOnputgauss)
        {
            bool cloudflag1 = false;
            Imgproc imgInput = new Imgproc();
            // imgInput = Gaussian_hight_PBL(pto, 20);
            imgOnputgauss = AutoThreshold_PBL(pto);
            // PRR_OBJECT1->AutoThreshold(PRR_OBJECT1);//取得分割阈值，最大迭代次数为100
            //通过比较阈值分布的点数，如果点数某个数值则说明没有云，如果点数小于某个数值则说明有云
            int count, countallpoint;
            count = 0;
            countallpoint = 0;
            for (int i = 0; i < imgOnputgauss.YUV_Y.GetLength(0); i++)
            {
                for (int j = Imgproc.cloudminiposition; j < imgOnputgauss.YUV_Y.GetLength(1); j++)
                {
                    countallpoint++;
                    if (imgOnputgauss.YUV_Y[i, j] == 255)
                    {
                        count++;
                    }
                }
            }
            if ((float)count / (float)countallpoint < 0.09)
            {
                cloudflag1 = true;//面积判断有云条件

            }
            else
            {
                cloudflag1 = false;//无云

            }
            //认为prr信号最大值出现在70个点一下不是云，70个点以是云
            /*   if (maxvalueposition > cloudminiposition)
               {
                   cloudflag2 = 1;//无云
               }
               else
               {
                   cloudflag2 = 0;//有云
               }*/
            return cloudflag1;

        }

        public float[,] Find_Cloud(Imgproc pto, float[,] PRRorg, Imgproc imgOnputgauss)
        {

            List<int> cloudbuttonposition = new List<int>();//(time1,h1)(time2,h2)(time2,h2)(time2,h2)......存储为这样的有序数对的一维数组格式
            List<int> cloudtopposition = new List<int>();
            Imgproc imgLIN = new Imgproc();
            Imgproc imgDil = new Imgproc();
            Imgproc imgInput = new Imgproc();
            Imgproc imgclouddy = new Imgproc();
            Imgproc ImgCloud = new Imgproc();
            float prrmax = GETPRRMAX(PRRorg);

            imgInput = AutoThreshold_PBL(pto);
            //imgInput.YUV_Y =(float[,])imgOnputgauss.YUV_Y.Clone();
            imgLIN = LinTran_PBL(imgInput);
            imgDil = Dilate_PBL(imgLIN);
            imgLIN = LinTran_PBL(imgDil);

            //PRR_OBJECT->Threshold(PRR_OBJECTcloud, 34);
            //求取云的差分信号
            for (int i = 0; i < Imgproc.weight; i++)
            {

                for (int j = Imgproc.cloudminiposition; j < Imgproc.biHeight - 2; j++)
                {
                    imgclouddy.YUV_Y[i, j] = imgLIN.YUV_Y[i, j + 1] - imgLIN.YUV_Y[i, j];
                }
            }

            //检测云上边界和下边界
            for (int i = 0; i < Imgproc.weight; i++)
            {

                for (int j = Imgproc.cloudminiposition; j < Imgproc.biHeight - 1; j++)
                {
                    if (imgclouddy.YUV_Y[i, j] == 255)
                    {
                        cloudbuttonposition.Add(i);
                        cloudbuttonposition.Add(j);
                    }
                    if (imgclouddy.YUV_Y[i, j] == -255)
                    {
                        cloudtopposition.Add(i);
                        cloudtopposition.Add(j);
                    }
                }

            }

            //对第一次云高进行校正，确定云底高度和云顶高度
            int s, k, countnum, po;

            po = 0;
            for (int i = 0; i < cloudbuttonposition.Count / 2; i++)
            {
                countnum = 0;
                s = cloudbuttonposition[2 * i];
                k = cloudbuttonposition[2 * i + 1];
                po = k - countnum;
                if (po < 0)
                {
                    po = 0;
                    continue;
                }
                while (PRRorg[s, po] > prrmax / 10)
                {
                    countnum++;
                    po = k - countnum;
                    if (po <= 0)
                    {
                        po = 0;
                        break;
                    }

                    ImgCloud.YUV_Y[s, po] = 255;


                }
                cloudbuttonposition[2 * i + 1] = po;
            }
            po = 0;
            for (int i = 0; i < cloudtopposition.Count / 2; i++)
            {
                countnum = 0;
                s = cloudtopposition[2 * i];
                k = cloudtopposition[2 * i + 1];
                po = k + countnum;
                if (po > Imgproc.biHeight)
                {
                    po = Imgproc.biHeight - 1;
                    continue;

                }
                while (PRRorg[s, po] > prrmax / 10)
                {
                    countnum++;
                    po = k + countnum;
                    if (po >= (Imgproc.biHeight - 1))
                    {
                        po = Imgproc.biHeight - 2;
                        break;
                    }
                    ImgCloud.YUV_Y[s, po] = 255;

                }
                cloudtopposition[2 * i + 1] = po;
            }

            //cloudminiposition云底位置一下认为不是云
            for (int i = 0; i < Imgproc.weight; i++)
            {

                for (int j = 0; j < Imgproc.cloudminiposition; j++)
                {
                    ImgCloud.YUV_Y[i, j] = 0;
                }
            }
            float[,] OnlyCloudDATA;
            //	PRR_cloud_del->AutoThreshold(PRR_cloud_del);
            //OnDraw(&dc,PRR_OBJECTout->YUV_Y); //调用了OnDraw
            OnlyCloudDATA = ImgCloud.YUV_Y;

            //将云上的部分全部清零，云底高降低100米
            for (int i = 0; i < cloudbuttonposition.Count / 2; i++)
            {

                for (int j = cloudbuttonposition[2 * i + 1] - 14; j < Imgproc.biHeight; j++)
                {
                    if (j < Imgproc.blindpoint)
                    {
                        j = Imgproc.blindpoint;
                    }
                    OnlyCloudDATA[cloudbuttonposition[2 * i], j] = 255;
                }

            }
            return OnlyCloudDATA;


        }

        public float[,] Del_Cloud(float[,] cloud, float[,] prrorg)
        {

            float[,] delclouddata = (float[,])prrorg.Clone();
            float[,] delclouddataGRAY = (float[,])prrorg.Clone();
            // float[,] delclouddataGRAY=new float[Imgproc.biWidth,Imgproc.biBitCount];
            for (int i = 0; i < Imgproc.weight; i++)
            {

                for (int j = Imgproc.cloudminiposition; j < Imgproc.biHeight; j++)
                {
                    if (cloud[i, j] == 255)
                    {
                        delclouddata[i, j] = 0;
                    }
                    else
                    {
                        delclouddata[i, j] = delclouddata[i, j];

                    }

                }

            }


            //求取扣除云之后的最大值
            int maxvalueposition_del_cloud;
            float prrmax_del_cloud;
            prrmax_del_cloud = delclouddata[0, 0];
            for (int i = 0; i < Imgproc.weight; i++)
            {

                for (int j = Imgproc.blindpoint; j < Imgproc.biHeight; j++)
                {
                    if (prrmax_del_cloud < delclouddata[i, j])
                    {
                        prrmax_del_cloud = delclouddata[i, j];
                        maxvalueposition_del_cloud = j;

                    }
                }
            }

            //统计法确定去除云后255对应的值；
            int[] counttab = new int[100];
            int[] counttab2 = new int[100];

            List<float> maxcol = new List<float>();
            float maxcolsingle;
            maxcolsingle = 0;
            for (int i = 0; i < Imgproc.weight; i++)
            {
                maxcolsingle = 0;
                for (int j = Imgproc.blindpoint; j < Imgproc.biHeight; j++)
                {
                    if (maxcolsingle < delclouddata[i, j])
                    {
                        maxcolsingle = delclouddata[i, j];
                    }

                }
                maxcol.Add(maxcolsingle);
            }
            float sum = 0, avg;
            for (int i = 0; i < maxcol.Count; i++)
            {
                sum = sum + maxcol[i];
            }
            avg = sum / (maxcol.Count);

            //将所有数值约定到0~255范围之内
            for (int i = 0; i < Imgproc.weight; i++)
            {
                for (int j = Imgproc.blindpoint; j < Imgproc.biHeight; j++)
                {
                    delclouddataGRAY[i, j] = (int)((delclouddata[i, j]) * (255 / (avg)) + 0.5);
                }
            }

            for (int i = 0; i < Imgproc.weight; i++)
            {
                for (int j = Imgproc.blindpoint; j < Imgproc.biHeight; j++)
                {
                    if (delclouddataGRAY[i, j] > 255)
                    {
                        delclouddataGRAY[i, j] = 255;
                    }

                    if (delclouddataGRAY[i, j] < 0)
                    {
                        delclouddataGRAY[i, j] = 0;
                    }

                }
            }
            return delclouddataGRAY;

        }
        public Dictionary<DateTime, List<float>> GetPBL(Dictionary<DateTime, List<float>> PRRorgDic, int bindpoint, int cloudbutton)
        /*
         public Dictionary<DateTime, float> GetPBL( Dictionary<DateTime, List<float>>  PRRorgDic, int bindpoint, int cloudbutton)
        参数一、Dictionary<DateTime, List<float>>  PRRorgDic：PRR原始数据
        参数二、int bindpoint：盲区高度，以采样点个数为单位，例如20个点，对应高度为7.5*20
        参数三、int cloudbutton：云的最低高度，以采样点个数为单位，例如70个点，对应高度为7.5*70
         */
        // public Dictionary<DateTime, float> GetPBL(Dictionary<DateTime, List<float>> PRRorgDic, int bindpoint, int cloudbutton)
        {

            int dechight = 400;
            Dictionary<DateTime, List<float>> dataPBL = new Dictionary<DateTime, List<float>>();
            List<DateTime> date = new List<DateTime>();
            float[,] PRRorg = new float[PRRorgDic.Count, dechight];
            int S = 0;
            foreach (DateTime KEY in PRRorgDic.Keys)
            {
                for (int i = 0; i < dechight; i++)
                {
                    PRRorg[S, i] = PRRorgDic[KEY][i];

                }
                date.Add(KEY);
                S++;
            }


            initialize(PRRorg.GetLength(1), PRRorg.GetLength(0), 8, bindpoint, cloudbutton);
            Imgproc ImgPRRorg = new Imgproc();
            Imgproc ImgPRRgray = new Imgproc();
            Imgproc ImgPRRgraythre = new Imgproc();
            Imgproc ImgPRRgauss = new Imgproc();
            Imgproc ImgprrPBL = new Imgproc();
            Imgproc ImgprrMed = new Imgproc();
            Imgproc ImgprrLin = new Imgproc();
            Imgproc ImgprrLin2 = new Imgproc();
            Imgproc ImgprrEro = new Imgproc();
            Imgproc ImgprrOpen = new Imgproc();
            Imgproc ImgprrCanny = new Imgproc();
            Imgproc Imgprrdil = new Imgproc();
            Imgproc Imgprrtrace = new Imgproc();
            Imgproc PRR_OBJECToutbl3 = new Imgproc();
            Imgproc PRR_OBJECToutbl5 = new Imgproc();


            List<int> dx = new List<int>();
            List<List<Point>> BoundaryPOINTall = new List<List<Point>>();
            float[,] PRRgray = new float[Imgproc.biWidth, Imgproc.biHeight];
            float[,] NOcloud = new float[Imgproc.biWidth, Imgproc.biHeight];
            float[,] DelCloudgray = new float[Imgproc.biWidth, Imgproc.biHeight];
            float[,] Cloud = new float[Imgproc.biWidth, Imgproc.biHeight];
            ImgPRRorg.YUV_Y = (float[,])PRRorg.Clone();
            PRRgray = PRRTOGRAY(PRRorg, 0.8f);

            ImgPRRgray.YUV_Y = (float[,])PRRgray.Clone();
            //{

            //    StringBuilder sb = new StringBuilder();//储存要保存的字符串
            //    for (int i = 0; i < PRRorg.GetLength(0); i++)
            //    {
            //        {
            //            for (int j = 0; j < PRRorg.GetLength(1); j++)
            //            {
            //                string myprint = "";
            //                myprint = PRRgray[i, j] + " ";
            //                sb.AppendFormat(myprint);
            //            }
            //            sb.AppendFormat("\n");
            //        }
            //    }
            //    FileStream fs = new FileStream("C:/Users/jingjing_gu/Desktop/SaveText.txt", FileMode.Create);//文件流对象
            //    StreamWriter sw = new StreamWriter(fs, Encoding.GetEncoding("GB2312"));//写入器
            //    sw.Write(sb.ToString());//操作
            //    //关闭
            //    sw.Close();
            //}


            cloudflagglobe = IsCloud(ImgPRRgray, ImgPRRgauss);


            if (cloudflagglobe)
            {
                Cloud = Find_Cloud(ImgPRRgray, PRRorg, ImgPRRgauss);
                DelCloudgray = Del_Cloud(Cloud, PRRorg);
                ImgprrPBL.YUV_Y = (float[,])DelCloudgray.Clone();

            }
            else
            {
                ImgprrPBL.YUV_Y = (float[,])PRRgray.Clone();
            }

            if (PRRorgDic.Count < 36)
            {
                ImgprrMed.YUV_Y = (float[,])ImgprrPBL.YUV_Y.Clone();
            }
            else
            {
                ImgprrMed = MedianFilter_PBL(ImgprrPBL);
            }

            ImgPRRgraythre = AutoThreshold_PBL(ImgprrMed);
            if (PRRorgDic.Count >= 36)
            {
                ImgprrLin = LinTran_PBL(ImgPRRgraythre);
                ImgprrEro = Erode_PBL(ImgprrLin);
                Imgproc ImgprrErotemp = new Imgproc();//之拷贝值拷贝应用
                ImgprrErotemp.YUV_Y = (float[,])ImgprrEro.YUV_Y.Clone();
                ImgprrOpen = Open_PBL(ImgprrErotemp);
                Imgprrdil = Dilate_PBL(ImgprrOpen);
                ImgprrLin2 = LinTran_PBL(Imgprrdil);
            }
            else
            {

                ImgprrLin2 = LinTran_PBL(ImgPRRgraythre);
            }

            ImgprrCanny = Canny_PBL(ImgprrLin2);
            ImgprrLin = LinTran_PBL(ImgprrCanny);
            int stopflag = 0;
            Point pos = new Point();
            List<float> pblstime = new List<float>();
            bool flag;
            //while(!stopflag)
            bool isflag = false;
            for (int linenum = 0; linenum < 5; linenum++)

            {
                isflag = false;
                if (stopflag != 0)
                {
                    break;
                }
                dx.Clear();

                //PRR_OBJECToutbl->InitPixels(255);
                ImgprrLin.TraceBoundary(Imgprrtrace);
                //OnDraw(&dc,PRR_OBJECToutbl->YUV_Y); //调用了OnDraw
                //	BoundaryPOINTall.push_back(BoundaryPOINT);

                /*  for (int j = 0; j < Imgproc.BoundaryPOINT.Count; j++)
                  {
                      float pbl = (float)(Imgproc.BoundaryPOINT[j].Y * 0.0075f);
                      dataPBL.Add(date[Imgproc.BoundaryPOINT[j].X], pbl);
                  }*/

                PRR_OBJECToutbl3.YUV_Y = (float[,])Imgprrtrace.YUV_Y.Clone();

                PRR_OBJECToutbl5 = Dilate_PBL(PRR_OBJECToutbl3);
                for (int w = 0; w < Imgproc.BoundaryPOINT.Count - 1; w++)
                {
                    dx.Add((int)(Imgproc.BoundaryPOINT[w + 1].X - Imgproc.BoundaryPOINT[w].X));
                }

                for (int w = 0; w < Imgproc.BoundaryPOINT.Count - 2; w++)
                {
                    if (dx[w] <= 0 && dx[w + 1] <= 0)// && dx[w+1]<=0 && dx[w+2]<=0 && dx[w+3]<=0)
                    {
                        Imgprrtrace.SetPixel(Imgproc.BoundaryPOINT[w].X, Imgproc.BoundaryPOINT[w].Y, (byte)Color.FromArgb(255, 255, 255).ToArgb()); //在新图像上标记边界
                        Imgprrtrace.SetPixel(Imgproc.BoundaryPOINT[w + 1].X, Imgproc.BoundaryPOINT[w + 1].Y, (byte)Color.FromArgb(255, 255, 255).ToArgb()); //在新图像上标记边界
                                                                                                                                                            // Imgprrtrace.SetPixel(Imgproc.BoundaryPOINT[w + 2].X, Imgproc.BoundaryPOINT[w + 2].Y, (byte)Color.FromArgb(255, 255, 255).ToArgb()); //在新图像上标记边界
                                                                                                                                                            // Imgprrtrace.SetPixel(Imgproc.BoundaryPOINT[w + 3].X, Imgproc.BoundaryPOINT[w + 3].Y, (byte)Color.FromArgb(255, 255, 255).ToArgb()); //在新图像上标记边界
                                                                                                                                                            //pos.x=w;
                                                                                                                                                            //BoundaryPOINT.erase(BoundaryPOINT.begin()+w,BoundaryPOINT.begin()+w+1);

                    }

                }


                //OnDraw(&dc,PRR_OBJECToutbl->YUV_Y); //调用了OnDraw

                Imgproc.BoundaryPOINT.Clear();
                for (int i = 0; i < Imgproc.weight; i++)
                {
                    flag = false;
                    for (int j = Imgproc.blindpoint; j < Imgproc.biHeight - 1; j++)
                    {
                        if (Imgprrtrace.YUV_Y[i, j] == 0)
                        {
                            pos.X = i;
                            pos.Y = j;
                            float pbl = (float)(pos.Y * 0.0075f);
                            pblstime.Add(pbl);

                            Imgproc.BoundaryPOINT.Add(pos);
                            flag = true;


                        }


                    }
                    if (flag)

                    {
                        if (linenum == 0)
                        {
                            dataPBL.Add(date[pos.X], pblstime);
                            pblstime = new List<float>();
                        }
                        else
                        {
                            foreach (DateTime key in dataPBL.Keys)
                            {
                                if (date[pos.X] == key)
                                {
                                    dataPBL[key].AddRange(pblstime);
                                    isflag = true;
                                    break;

                                }


                            }
                            if (!isflag)
                            {
                                dataPBL.Add(date[pos.X], pblstime);

                            }
                            pblstime = new List<float>();

                        }

                    }

                }

                if (Imgproc.BoundaryPOINT.Count > 6)
                {
                    BoundaryPOINTall.Add(Imgproc.BoundaryPOINT);//记录检测图片中所有连续曲线
                }
                Imgproc.BoundaryPOINT = null;
                // vector<POINT>().swap(BoundaryPOINT);  //释放内存
                //消除已经检测到的点
                for (int i = 0; i < Imgproc.weight; i++)
                {

                    for (int j = Imgproc.blindpoint; j < Imgproc.biHeight - 1; j++)
                    {
                        if (PRR_OBJECToutbl5.YUV_Y[i, j] == 0)
                        {
                            ImgprrLin.YUV_Y[i, j] = 255;
                        }


                    }
                }

                stopflag = 255;
                for (int i = 0; i < Imgproc.weight; i++)
                {

                    for (int j = Imgproc.blindpoint; j < Imgproc.biHeight - 1; j++)
                    {
                        stopflag = stopflag * (int)ImgprrLin.YUV_Y[i, j];
                    }
                }


            }
            //  List<float> pblsinglelist = new List<float>();
            //   for (int k = 0;k<BoundaryPOINTall.Count;k++)
            //  {
            /*int k = 0;
                    for (int j = 0; j < BoundaryPOINTall[k].Count; j++)
                    {
                        float pbl = (float)(BoundaryPOINTall[k][j].Y *0.0075f);

                        dataPBL.Add(date[BoundaryPOINTall[k][j].X], pbl);
                    }*/


            //   }
            /*  //   for (int k = 0;k<BoundaryPOINTall.Count;k++)
              //  {
              int k = 0;
              for (int j = 0; j < Imgproc.BoundaryPOINT.Count; j++)
              {
                  float pbl = (float)(Imgproc.BoundaryPOINT[j].Y * 0.0075f);
                  dataPBL.Add(date[Imgproc.BoundaryPOINT[j].X], pbl);
              }


              //   }*/

            //  PRRorgDic.Clear();
            //   Dictionary<DateTime, float> dataPBLsingle = new Dictionary<DateTime, float>();
            //    foreach (DateTime KEY in dataPBL.Keys)
            //{
            //    dataPBLsingle.Add(KEY, dataPBL[KEY][0]);

            //}

            return dataPBL;
            // return dataPBLsingle;

        }




    }
}
