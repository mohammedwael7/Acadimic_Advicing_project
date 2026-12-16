// import { createContext, useContext, useState } from "react";

// const AuthContext = createContext(null);

// export function AuthProvider({ children }) {
//   const [token, setToken] = useState(localStorage.getItem("token"));
//   const [student, setStudent] = useState(null); // بيانات الطالب (الاسم، الرقم، الصورة)

//   const loginUser = (newToken, studentData = null) => {
//     localStorage.setItem("token", newToken);
//     setToken(newToken);
//     setStudent(studentData);
//   };

//   const logout = () => {
//     localStorage.removeItem("token");
//     setToken(null);
//     setStudent(null);
//   };

//   return (
//     <AuthContext.Provider value={{ token, student, setStudent, loginUser, logout }}>
//       {children}
//     </AuthContext.Provider>
//   );
// }

// export const useAuth = () => useContext(AuthContext);

import { createContext, useContext, useState } from "react";

const AuthContext = createContext(null);

export function AuthProvider({ children }) {
  const [token, setToken] = useState(localStorage.getItem("token"));
  const [student, setStudent] = useState(() => {
    try {
      return JSON.parse(localStorage.getItem("student"));
    } catch {
      return null;
    }
  });

  const loginUser = (newToken, studentData = null) => {
    localStorage.setItem("token", newToken);
    localStorage.setItem("student", JSON.stringify(studentData));
    setToken(newToken);
    setStudent(studentData);
  };

  const logout = () => {
    localStorage.removeItem("token");
    localStorage.removeItem("student");
    setToken(null);
    setStudent(null);
  };

  return (
    <AuthContext.Provider value={{ token, student, setStudent, loginUser, logout }}>
      {children}
    </AuthContext.Provider>
  );
}

// eslint-disable-next-line react-refresh/only-export-components
export const useAuth = () => useContext(AuthContext);