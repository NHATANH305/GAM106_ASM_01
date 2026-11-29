import { Barlow, Barlow_Condensed } from "next/font/google";
import Link from "next/link";
import "./globals.css";

const barlow = Barlow({
  subsets: ["vietnamese"],
  weight: ["400", "600", "700"],
  variable: "--font-barlow",
  display: "swap",
});

const barlowCondensed = Barlow_Condensed({
  subsets: ["vietnamese"],
  weight: ["600", "700"],
  variable: "--font-barlow-condensed",
  display: "swap",
});

export const metadata = {
  title: "Sương Lĩnh — Game nhập vai",
  description: "Sương Lĩnh, game nhập vai phiêu lưu: đăng ký, tạo nhân vật và khám phá ba lớp Warrior, Mage, Archer.",
};

export default function RootLayout({ children }) {
  return (
    <html lang="vi" className={`${barlow.variable} ${barlowCondensed.variable}`}>
      <body>
        <header className="site-header">
          <div className="inner">
            <Link className="brand" href="/">Sương Lĩnh</Link>
            <nav className="site-nav">
              <Link href="/#lop">Ba lớp</Link>
              <Link href="/dang-nhap">Đăng nhập</Link>
              <Link href="/tai-khoan">Tài khoản</Link>
            </nav>
          </div>
        </header>
        <main className="container">{children}</main>
        <footer className="site-footer">
          <div className="inner">
            <p>Sương Lĩnh — game nhập vai do sinh viên GAM106 xây dựng.</p>
            <nav>
              <Link href="/dang-nhap">Đăng nhập</Link>
              <Link href="/tai-khoan">Tài khoản</Link>
              <Link href="/nguon-anh">Nguồn ảnh</Link>
            </nav>
          </div>
        </footer>
      </body>
    </html>
  );
}
