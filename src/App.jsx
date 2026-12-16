import { Routes, Route } from "react-router-dom";
import Login from "./pages/Login";
import GetCode from "./pages/GetCode";
import Dashboard from "./pages/Dashboard";
import Placeholder from "./pages/Placeholder";
import MainLayout from "./layouts/MainLayout";
import ProtectedRoute from "./routes/ProtectedRoute";
import AcademicProfile from "./pages/AcademicProfile";
import StudyPlan from "./pages/StudyPlan";
import Courses from "./pages/Courses";
import Registration from "./pages/Registration";
import Transcript from "./pages/Transcript";
import Advising from "./pages/Advising";
import MeetingRequest from "./pages/MeetingRequest";
import MeetingSent from "./pages/MeetingSent";
import GraduationProgress from "./pages/GraduationProgress";
import Notifications from "./pages/Notifications";
import Settings from "./pages/Settings";

function App() {
  return (
    <Routes>
      <Route path="/" element={<Login />} />
      <Route path="/get-code" element={<GetCode />} />

      <Route
        element={
          <ProtectedRoute>
            <MainLayout />
          </ProtectedRoute>
        }
      >
        <Route path="/dashboard" element={<Dashboard />} />
        <Route path="/academic-profile" element={<AcademicProfile />} />
        <Route path="/study-plan" element={<StudyPlan />} />
        <Route path="/courses" element={<Courses />} />
        <Route path="/course-registration" element={<Registration />} />
        <Route path="/transcript" element={<Transcript />} />
        <Route path="/graduation-progress" element={<GraduationProgress />} />
        <Route path="/advising" element={<Advising />} />
        <Route path="/advising/request" element={<MeetingRequest />} />
        <Route path="/advising/sent" element={<MeetingSent />} />
        <Route path="/advising" element={<Placeholder title="الإرشاد الأكاديمي" />} />
        <Route path="/notifications" element={<Notifications />} />
        <Route path="/settings" element={<Settings />} />
      </Route>
    </Routes>
  );
}

export default App;