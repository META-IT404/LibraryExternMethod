using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace LibraryExternMethod
{
    public static class LibraryExternMethod
    {
        private const int BM_CLICK = 245;

        private const int CB_SELECTSTRING = 333;

        private const int CB_SETCURSEL = 334;

        private const int WM_LBUTTONDOWN = 513;

        private const int WM_LBUTTONUP = 514;

        private const int BM_GETCHECK = 240;

        private const int CB_SHOWDROPDOWN = 335;
        [DllImport("user32.dll")]
        public static extern IntPtr GetActiveWindow();

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int uMsg, int wParam, int lParam);

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int uMsg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int uMsg, IntPtr wParam, string lParam);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("user32.dll")]
        public static extern bool SetWindowText(IntPtr hWnd, string text);

        [DllImport("user32.dll")]
        public static extern IntPtr FindWindowEx(IntPtr hwndParent, IntPtr hwndChildAfter, string lpszClass, string lpszWindow);

        public static IntPtr MakeParam(int low, int hight)
        {
            return (IntPtr)((low & 65535) | hight << 16);
        }

        private static ArrayList GetAllChildrenWindowHandles(IntPtr hParent, int maxCount)
        {
            ArrayList arrayList = new ArrayList();
            int i = 0;
            IntPtr hwndChildAfter = IntPtr.Zero;
            IntPtr intPtr = IntPtr.Zero;
            while (i < maxCount)
            {
                intPtr = LibraryExternMethod.FindWindowEx(hParent, hwndChildAfter, null, null);
                bool flag = intPtr == IntPtr.Zero;
                if (flag)
                {
                    int lastWin32Error = Marshal.GetLastWin32Error();
                    break;
                }
                arrayList.Add(intPtr);
                hwndChildAfter = intPtr;
                i++;
            }
            return arrayList;
        }

        public static long GetCheckCheckBoxOrOptionBox(IntPtr ptr, string nameClass, string nameWindow)
        {
            long result = -1L;
            foreach (object obj in LibraryExternMethod.GetAllChildrenWindowHandles(ptr, 20))
            {
                IntPtr intPtr = (IntPtr)obj;
                bool flag = intPtr != IntPtr.Zero;
                if (flag)
                {
                    IntPtr intPtr2 = LibraryExternMethod.FindWindowEx(intPtr, IntPtr.Zero, nameClass, nameWindow);
                    bool flag2 = intPtr2 != IntPtr.Zero;
                    if (flag2)
                    {
                        result = (long)LibraryExternMethod.SendMessage(intPtr2, BM_GETCHECK, 0, 0);
                    }
                }
                LibraryExternMethod.GetCheckCheckBoxOrOptionBox(intPtr, nameClass, nameWindow);
            }
            return result;
        }

        public static void ClickButton(IntPtr ptr, string nameClass, string nameWindow)
        {
            foreach (object obj in LibraryExternMethod.GetAllChildrenWindowHandles(ptr, 20))
            {
                IntPtr intPtr = (IntPtr)obj;
                bool flag = intPtr != IntPtr.Zero;
                if (flag)
                {
                    IntPtr intPtr2 = LibraryExternMethod.FindWindowEx(intPtr, IntPtr.Zero, nameClass, nameWindow);
                    bool flag2 = intPtr2 != IntPtr.Zero;
                    if (flag2)
                    {
                        LibraryExternMethod.SendMessage(intPtr2, BM_CLICK, 0, 0);
                    }
                }
                LibraryExternMethod.ClickButton(intPtr, nameClass, nameWindow);
            }
        }
        public static bool Click { get; set; }
        public static void ClickMouse(IntPtr ptr, string nameClass, string nameWindow, int lowX, int hightY)
        {
            foreach (object obj in LibraryExternMethod.GetAllChildrenWindowHandles(ptr, 20))
            {
                IntPtr intPtr = (IntPtr)obj;
                bool flag = intPtr != IntPtr.Zero;
                if (flag)
                {
                    IntPtr intPtr2 = LibraryExternMethod.FindWindowEx(intPtr, IntPtr.Zero, nameClass, nameWindow);
                    bool flag2 = intPtr2 != IntPtr.Zero;
                    if (flag2)
                    {
                        LibraryExternMethod.SendMessage(intPtr2, WM_LBUTTONDOWN, IntPtr.Zero, LibraryExternMethod.MakeParam(lowX, hightY));
                        LibraryExternMethod.SendMessage(intPtr2, WM_LBUTTONUP, IntPtr.Zero, LibraryExternMethod.MakeParam(lowX, hightY));
                        Click = true;
                    }
                }
                LibraryExternMethod.ClickMouse(intPtr, nameClass, nameWindow, lowX, hightY);
            }
        }

        public static void ClickMouse(IntPtr ptr, string nameClass, string nameWindow, int lowX, int hightY, string nameItem)
        {
            foreach (object obj in LibraryExternMethod.GetAllChildrenWindowHandles(ptr, 20))
            {
                IntPtr intPtr = (IntPtr)obj;
                bool flag = intPtr != IntPtr.Zero;
                if (flag)
                {
                    IntPtr intPtr2 = LibraryExternMethod.FindWindowEx(intPtr, IntPtr.Zero, nameClass, nameWindow);
                    bool flag2 = intPtr2 != IntPtr.Zero;
                    if (flag2)
                    {
                        LibraryExternMethod.SendMessage(intPtr2, WM_LBUTTONDOWN, IntPtr.Zero, LibraryExternMethod.MakeParam(lowX, hightY));
                        LibraryExternMethod.SendMessage(intPtr2, WM_LBUTTONUP, IntPtr.Zero, LibraryExternMethod.MakeParam(lowX, hightY));
                        LibraryExternMethod.SendMessage(intPtr2, CB_SELECTSTRING, IntPtr.Zero, nameItem);
                        LibraryExternMethod.SendMessage(intPtr2, WM_LBUTTONDOWN, IntPtr.Zero, LibraryExternMethod.MakeParam(lowX, hightY));
                        LibraryExternMethod.SendMessage(intPtr2, WM_LBUTTONUP, IntPtr.Zero, LibraryExternMethod.MakeParam(lowX, hightY));
                    }
                }
                LibraryExternMethod.ClickMouse(intPtr, nameClass, nameWindow, lowX, hightY, nameItem);
            }
        }

        public static void ClickComboBox(IntPtr ptr, string nameClass, string nameWindow, string nameItem)
        {
            foreach (object obj in LibraryExternMethod.GetAllChildrenWindowHandles(ptr, 20))
            {
                IntPtr intPtr = (IntPtr)obj;
                bool flag = intPtr != IntPtr.Zero;
                if (flag)
                {
                    IntPtr intPtr2 = LibraryExternMethod.FindWindowEx(intPtr, IntPtr.Zero, nameClass, nameWindow);
                    bool flag2 = intPtr2 != IntPtr.Zero;
                    if (flag2)
                    {
                        LibraryExternMethod.SendMessage(intPtr2, CB_SHOWDROPDOWN, 1, 0);
                        LibraryExternMethod.SendMessage(intPtr2, CB_SELECTSTRING, IntPtr.Zero, nameItem);
                    }
                }
                LibraryExternMethod.ClickComboBox(intPtr, nameClass, nameWindow, nameItem);
            }
        }

        public static void SetNameItemComboBox(IntPtr ptr, string nameClass, string nameWindow, string nameItem)
        {
            foreach (object obj in LibraryExternMethod.GetAllChildrenWindowHandles(ptr, 20))
            {
                IntPtr intPtr = (IntPtr)obj;
                bool flag = intPtr != IntPtr.Zero;
                if (flag)
                {
                    IntPtr intPtr2 = LibraryExternMethod.FindWindowEx(intPtr, IntPtr.Zero, nameClass, nameWindow);
                    bool flag2 = intPtr2 != IntPtr.Zero;
                    if (flag2)
                    {
                        LibraryExternMethod.SendMessage(intPtr2, CB_SELECTSTRING, IntPtr.Zero, nameItem);
                    }
                }
                LibraryExternMethod.SetNameItemComboBox(intPtr, nameClass, nameWindow, nameItem);
            }
        }

        public static void SetNameItemComboBox(IntPtr ptr, string nameClass, string nameWindow, int itemIndex)
        {
            foreach (object obj in LibraryExternMethod.GetAllChildrenWindowHandles(ptr, 20))
            {
                IntPtr intPtr = (IntPtr)obj;
                bool flag = intPtr != IntPtr.Zero;
                if (flag)
                {
                    IntPtr intPtr2 = LibraryExternMethod.FindWindowEx(intPtr, IntPtr.Zero, nameClass, nameWindow);
                    bool flag2 = intPtr2 != IntPtr.Zero;
                    if (flag2)
                    {
                        LibraryExternMethod.SendMessage(intPtr2, CB_SETCURSEL, itemIndex, 0);
                    }
                }
                LibraryExternMethod.SetNameItemComboBox(intPtr, nameClass, nameWindow, itemIndex);
            }
        }

        public static void RenameWindowTitle(IntPtr ptr, string nameClass, string nameWindow, string newName)
        {
            foreach (object obj in LibraryExternMethod.GetAllChildrenWindowHandles(ptr, 20))
            {
                IntPtr intPtr = (IntPtr)obj;
                bool flag = intPtr != IntPtr.Zero;
                if (flag)
                {
                    IntPtr intPtr2 = LibraryExternMethod.FindWindowEx(intPtr, IntPtr.Zero, nameClass, nameWindow);
                    bool flag2 = intPtr2 != IntPtr.Zero;
                    if (flag2)
                    {
                        LibraryExternMethod.SetWindowText(intPtr2, newName);
                    }
                }
                LibraryExternMethod.RenameWindowTitle(intPtr, nameClass, nameWindow, newName);
            }
        }


    }
}
