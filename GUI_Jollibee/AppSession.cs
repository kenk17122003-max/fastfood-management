using ET_Jollibee;

namespace GUI_Jollibee
{
    internal static class AppSession
    {
        public static ET_NguoiDungDangNhap CurrentUser { get; set; }

        public static int MaChiNhanhGioiHan
        {
            get
            {
                if (CurrentUser == null || CurrentUser.LaAdmin)
                    return 0;

                return CurrentUser.MaChiNhanh;
            }
        }
    }
}
