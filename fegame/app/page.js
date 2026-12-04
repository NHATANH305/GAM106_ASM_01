import Image from "next/image";
import Link from "next/link";

const classes = [
  {
    name: "Warrior",
    file: "/images/warrior.jpg",
    alt: "Hiệp sĩ mặc áo giáp trong lớp Warrior",
    description: "Tiền tuyền cứng cáp, đứng đầu hàng trận và giữ vững đội hình.",
  },
  {
    name: "Mage",
    file: "/images/mage.jpg",
    alt: "Gậy phép của lớp Mage",
    description: "Điều khiển phép thuật từ xa, gây sát thương diện rộng.",
  },
  {
    name: "Archer",
    file: "/images/archer.jpg",
    alt: "Hình điêu khắc cung thủ lớp Archer",
    description: "Bắn chính xác từ khoảng cách xa, linh hoạt trên chiến trường.",
  },
];

export default function HomePage() {
  return (
    <>
      <link rel="preload" as="image" href="/images/hero.jpg" />
      <section className="hero">
        <div className="hero-image">
          <Image src="/images/hero.jpg" alt="Lâu đài Dunvegan trong làn sương sớm" fill priority sizes="100vw" />
        </div>
        <div className="hero-overlay" />
        <div className="hero-content">
          <h1>Sương Lĩnh, game nhập vai</h1>
          <p className="muted">
            Khám phá vùng đất bị sương bao phủ, chọn lớp nhân vật và viết tiếp câu chuyện của riêng bạn.
          </p>
          <div className="hero-actions">
            <Link className="btn btn-primary" href="/dang-nhap">Tạo tài khoản</Link>
            <Link className="btn" href="#lop">Xem ba lớp</Link>
          </div>
        </div>
      </section>

      <section>
        <h2>Thế giới game</h2>
        <p className="muted">
          Sương Lĩnh là vùng đất của những lâu đài cổ và rừng sương quanh năm.
          Người chơi bắt đầu từ một nhân vật cấp 1 và dần mở ra những vùng đất mới.
        </p>
        <div className="image-box">
          <Image src="/images/world-1.jpg" alt="Khu rừng trong sương" fill sizes="100vw" />
        </div>
        <div className="image-box image-box-second">
          <Image src="/images/world-2.jpg" alt="Sương bao quanh hồ và dãy núi" fill sizes="100vw" />
        </div>
      </section>

      <section id="lop">
        <h2>Ba lớp nhân vật</h2>
        <div className="card-grid">
          {classes.map((item) => (
            <article className="card" key={item.name}>
              <div className="image-box">
                <Image src={item.file} alt={item.alt} fill sizes="(max-width: 960px) 100vw, 33vw" />
              </div>
              <h3>{item.name}</h3>
              <p className="muted">{item.description}</p>
            </article>
          ))}
        </div>
      </section>

      <section>
        <h2>Chỉ số nhân vật</h2>
        <p className="muted">
          Cấp từ 1 đến 100, máu khởi đầu 100 và có thể tăng tới 100.000.
          Tên nhân vật dài 2 đến 50 ký tự; mật khẩu tối thiểu 6 ký tự.
        </p>
        <div className="image-box">
          <Image src="/images/stats.png" alt="Bản đồ minh họa các vùng đất và chỉ số nhân vật" fill sizes="100vw" />
        </div>
      </section>

      <section>
        <h2>Ba bước vào game</h2>
        <p className="muted">Đăng ký tài khoản, đăng nhập để nhận token, rồi tạo nhân vật đầu tiên.</p>
        <div className="image-box">
          <Image src="/images/steps.jpg" alt="Đường mòn trong rừng, biểu tượng cho ba bước vào game" fill sizes="100vw" />
        </div>
        <p><Link className="btn btn-primary" href="/dang-nhap">Tạo tài khoản</Link></p>
      </section>
    </>
  );
}
