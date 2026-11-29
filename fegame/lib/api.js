const TOKEN_KEY = "token";
const USERNAME_KEY = "username";

function read(key) {
  if (typeof window === "undefined") return null;
  return window.localStorage.getItem(key);
}

export function getToken() {
  return read(TOKEN_KEY);
}

export function getUsername() {
  return read(USERNAME_KEY);
}

export function saveLogin(token, username) {
  window.localStorage.setItem(TOKEN_KEY, token);
  window.localStorage.setItem(USERNAME_KEY, username);
}

export function logout() {
  window.localStorage.removeItem(TOKEN_KEY);
  window.localStorage.removeItem(USERNAME_KEY);
}

function makeError(status, message) {
  const error = new Error(message);
  error.status = status;
  return error;
}

export async function callApi(path, method = "GET", body) {
  const headers = { "Content-Type": "application/json" };
  const token = getToken();
  if (token) headers.Authorization = `Bearer ${token}`;

  let response;
  try {
    response = await fetch(`${process.env.NEXT_PUBLIC_API_URL}${path}`, {
      method,
      headers,
      body: body === undefined ? undefined : JSON.stringify(body),
    });
  } catch {
    throw makeError(0, "Không kết nối được máy chủ API. Hãy kiểm tra BE đã chạy chưa.");
  }

  const status = response.status;
  if (status === 204) return null;

  const text = await response.text();
  let data = null;
  if (text) {
    try {
      data = JSON.parse(text);
    } catch {
      data = null;
    }
  }

  if (response.ok) return data;

  if (status === 401 && !text) {
    throw makeError(401, "Phiên đăng nhập hết hạn, hãy đăng nhập lại.");
  }

  let message = "";
  if (data?.errors) {
    message = Object.values(data.errors).flat()[0] || "";
  } else if (data?.message) {
    message = data.message;
  }
  if (!message) message = `Lỗi ${status}`;
  throw makeError(status, message);
}
