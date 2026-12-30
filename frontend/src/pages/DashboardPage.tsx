
import { Box, Card, CardContent, Typography } from "@mui/material";
import Sidebar from "../layouts/Sidebar";
import Topbar from "../layouts/Topbar";

const stats = [
  {
    label: "Total Projects",
    value: "—",
    description: "Projects in your workspace",
  },
  {
    label: "My Tasks",
    value: "—",
    description: "Tasks assigned to you",
  },
  {
    label: "Active Sprints",
    value: "—",
    description: "Sprints currently running",
  },
  {
    label: "Team Members",
    value: "—",
    description: "People in your workspace",
  },
];

function DashboardPage() {
  return (
    <Box
      sx={{
        display: "flex",
        minHeight: "100vh",
        bgcolor: "#F7F6F1",
      }}
    >
      <Sidebar />

      <Box
        component="main"
        sx={{
          flexGrow: 1,
          minWidth: 0,
          p: { xs: 3, md: 4 },
        }}
      >
        <Topbar />

        <Box
          sx={{
            p: { xs: 3, md: 4 },
            mb: 4,
            borderRadius: "16px",
            bgcolor: "#68745B",
            color: "#FFFFFF",
          }}
        >
          <Typography
            sx={{
              fontFamily: "Manrope, sans-serif",
              fontSize: 24,
              fontWeight: 800,
              mb: 1,
            }}
          >
            Welcome to AgileFlow
          </Typography>

          <Typography
            sx={{
              fontSize: 14,
              opacity: 0.9,
              maxWidth: 600,
            }}
          >
            Organize your projects, manage your tasks, and collaborate with
            your team — all in one workspace.
          </Typography>
        </Box>

        <Typography
          sx={{
            fontFamily: "Manrope, sans-serif",
            fontSize: 18,
            fontWeight: 700,
            color: "#292923",
            mb: 2,
          }}
        >
          Workspace Overview
        </Typography>

        <Box
          sx={{
            display: "grid",
            gridTemplateColumns: {
              xs: "1fr",
              sm: "repeat(2, 1fr)",
              xl: "repeat(4, 1fr)",
            },
            gap: 2.5,
          }}
        >
          {stats.map((stat) => (
            <Card
              key={stat.label}
              elevation={0}
              sx={{
                border: "1px solid #E6E3DA",
                borderRadius: "12px",
                bgcolor: "#FFFFFF",
              }}
            >
              <CardContent sx={{ p: 2.5 }}>
                <Typography
                  sx={{
                    fontSize: 13,
                    color: "#77766D",
                    mb: 2,
                  }}
                >
                  {stat.label}
                </Typography>

                <Typography
                  sx={{
                    fontFamily: "Manrope, sans-serif",
                    fontSize: 30,
                    fontWeight: 800,
                    color: "#292923",
                    mb: 1,
                  }}
                >
                  {stat.value}
                </Typography>

                <Typography
                  sx={{
                    fontSize: 12,
                    color: "#A99F8D",
                  }}
                >
                  {stat.description}
                </Typography>
              </CardContent>
            </Card>
          ))}
        </Box>

        <Box
          sx={{
            mt: 4,
            p: 3,
            bgcolor: "#FFFFFF",
            border: "1px solid #E6E3DA",
            borderRadius: "12px",
          }}
        >
          <Typography
            sx={{
              fontFamily: "Manrope, sans-serif",
              fontSize: 16,
              fontWeight: 700,
              color: "#292923",
              mb: 1,
            }}
          >
            Getting Started
          </Typography>

          <Typography
            sx={{
              fontSize: 13,
              color: "#77766D",
            }}
          >
            Your project statistics and recent activities will appear here
            once the workspace features are connected.
          </Typography>
        </Box>
      </Box>
    </Box>
  );
}

export default DashboardPage;
