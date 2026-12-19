import studentsData from "../data/advisorStudents.json";

// دلوقتي: JSON محلي. لما الباك إند يجهز بدّلي المحتوى بالـ fetch اللي تحت.
export const getAdvisorStudents = async () => {
  return studentsData.students;

  // const res = await fetch("/api/v1/advisor/students", {
  //   headers: { Authorization: `Bearer ${localStorage.getItem("token")}` },
  // });
  // const data = await res.json();
  // return data.students;
};