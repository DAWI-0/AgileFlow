
import { useEffect, useState } from "react";
import { useNavigate, useParams } from "react-router-dom";
import {
  Alert,
  Box,
  Button,
  CircularProgress,
  Paper,
  Stack,
  Typography,
} from "@mui/material";

import ArrowBackOutlinedIcon from "@mui/icons-material/ArrowBackOutlined";
import GroupsOutlinedIcon from "@mui/icons-material/GroupsOutlined";
import CalendarTodayOutlinedIcon from "@mui/icons-material/CalendarTodayOutlined";

import Sidebar from "../layouts/Sidebar";
import Topbar from "../layouts/Topbar";
import projectService from "../services/projectService";
import type { ProjectResponseDto } from "../types/project";
import ProjectMembers from "../components/ProjectMembers";

export default function ProjectDetailsPage() {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();

  const [project, setProject] = useState<ProjectResponseDto | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");

  useEffect(() => {
    const fetchProject = async () => {
      if (!id) {
        setError("Invalid project ID.");
        setLoading(false);
        return;
      }

      try {
        const data = await projectService.getProjectById(id);
        setProject(data);
      } catch {
        setError("Unable to load this project.");
      } finally {
        setLoading(false);
      }
    };

    void fetchProject();
  }, [id]);

  return (
    <Box sx={{ display: "flex", minHeight: "100vh", bgcolor: "#F7F6F1" }}>
      <Sidebar />

      <Box sx={{ flexGrow: 1, minWidth: 0 }}>
        <Topbar />

        <Box sx={{ p: { xs: 2, md: 4 }, maxWidth: 1400, mx: "auto" }}>
          <Button
            startIcon={<ArrowBackOutlinedIcon />}
            onClick={() => navigate("/projects")}
            sx={{ color: "#68745B", textTransform: "none", mb: 3 }}
          >
            Back to projects
          </Button>

          {loading ? (
            <Box sx={{ display: "flex", justifyContent: "center", py: 8 }}>
              <CircularProgress />
            </Box>
          ) : error ? (
            <Alert severity="error">{error}</Alert>
          ) : project ? (
            <Stack spacing={4}>
              <Paper
                elevation={0}
                sx={{
                  p: { xs: 3, md: 4 },
                  border: "1px solid #E6E3DA",
                  borderRadius: 3,
                  bgcolor: "#FFFFFF",
                }}
              >
                <Typography
                  variant="overline"
                  sx={{ color: "#68745B", fontWeight: 700 }}
                >
                  PROJECT OVERVIEW
                </Typography>

                <Typography
                  variant="h4"
                  sx={{
                    mt: 1,
                    mb: 2,
                    fontWeight: 700,
                    color: "#292923",
                  }}
                >
                  {project.name}
                </Typography>

                <Typography sx={{ color: "#77766D", mb: 3 }}>
                  {project.description || "No description provided."}
                </Typography>

                <Stack
                  direction={{ xs: "column", sm: "row" }}
                  spacing={3}
                >
                  <Stack
  direction="row"
  spacing={1}
  sx={{ alignItems: "center" }}
>
  <CalendarTodayOutlinedIcon sx={{ color: "#68745B" }} />
  <Typography variant="body2" sx={{ color: "#77766D" }}>
    Created:{" "}
    {new Date(project.createdAt).toLocaleDateString()}
  </Typography>
</Stack>

                 <Stack
  direction="row"
  spacing={1}
  sx={{ alignItems: "center" }}
>
  <GroupsOutlinedIcon sx={{ color: "#68745B" }} />
  <Typography variant="body2" sx={{ color: "#77766D" }}>
    Project team
  </Typography>
</Stack>
                </Stack>
              </Paper>

              <ProjectMembers projectId={project.id} />
            </Stack>
          ) : (
            <Alert severity="warning">Project not found.</Alert>
          )}
        </Box>
      </Box>
    </Box>
  );
}

