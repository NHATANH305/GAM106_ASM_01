const base = "https://commons.wikimedia.org/wiki/File:";

const sources = [
  { file: "hero.jpg", alt: "Lâu đài Dunvegan trong sương", author: "Klaus with K", license: "CC BY-SA 3.0", link: base + "Dunvegan_Castle_in_the_mist01editcrop_2007-08-22.jpg" },
  { file: "world-1.jpg", alt: "Rừng trong sương", author: "Scott Wylie", license: "CC BY 4.0", link: base + "Forest_in_the_mist_03.jpg" },
  { file: "world-2.jpg", alt: "Sương bao quanh hồ và dãy núi", author: "Michal Klajban", license: "CC BY-SA 4.0", link: base + "Fog_around_Lake_Heron,_Taylor_Range,_Canterbury,_New_Zealand.jpg" },
  { file: "warrior.jpg", alt: "Hiệp sĩ mặc áo giáp", author: "Saffron Blaze", license: "CC BY-SA 3.0", link: base + "Knight-in-Shining-Armour.jpg" },
  { file: "mage.jpg", alt: "Gậy phép", author: "Djlazyd", license: "CC0", link: base + "509_Vatos_Wizard_Staff.jpg" },
  { file: "archer.jpg", alt: "Cung thủ bằng đá", author: "Mary Harrsch", license: "CC BY-SA 4.0", link: base + "Archer_stringing_a_bow_India_Madhya_Pradesh_11th_century_CE_Sandstone.jpg" },
  { file: "stats.png", alt: "Bản đồ các vùng đất", author: "Skaalr", license: "CC0", link: base + "Map_of_Known_Gor_-_Detailed.png" },
  { file: "steps.jpg", alt: "Đường mòn trong rừng", author: "Khác giả không rõ", license: "Public domain", link: base + "Forest_path.jpg" },
];

export default function NguonAnhPage() {
  return (
    <>
      <h1>Nguồn ảnh</h1>
      <p className="muted">
        Ảnh lấy từ Wikimedia Commons theo giấy phép cho phép dùng lại. Ảnh CC BY và CC BY-SA đều ghi rõ tác giả bên dưới.
      </p>
      <ul className="source-list">
        {sources.map((item) => (
          <li key={item.file}>
            <strong>{item.file}</strong> — {item.alt}. Tác giả: {item.author}. Giấy phép: {item.license}. Trang gốc:{" "}
            <a href={item.link} target="_blank" rel="noopener noreferrer">{item.link}</a>
          </li>
        ))}
      </ul>
    </>
  );
}
