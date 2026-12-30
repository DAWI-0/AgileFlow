
import { useCallback, useEffect, useState } from "react";
import {
  Box,
  Button,
  Card,
  CardContent,
  CircularProgress,
  Dialog,
  DialogActions,
  DialogContent,
  DialogTitle,
  TextField,
  Typography,
  Alert,
  IconButton,
  Tooltip,
} from "@mui/material";

import AddOutlinedIcon from "@mui/icons-material/AddOutlined";
import EditOutlinedIcon from "@mui/icons-material/EditOutlined";
import DeleteOutlineOutlinedIcon from "@mui/icons-material/DeleteOutlineOutlined";
import VisibilityOutlinedIcon from "@mui/icons-material/VisibilityOutlined";

import Sidebar from "../layouts/Sidebar";
import Topbar from "../layouts/Topbar";
import projectService from "../services/projectService";
import type { ProjectResponseDto } from "../types/project";
import { useNavigate } from "react-router-dom";

function ProjectsPage() {
  const [projects, setProjects] = useState<ProjectResponseDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState("");

  const [open, setOpen] = useState(false);
  const [deleteOpen, setDeleteOpen] = useState(false);

  const [selectedProject, setSelectedProject] =
    useState<ProjectResponseDto | null>(null);

  const [name, setName] = useState("");
  const [description, setDescription] = useState("");

  const navigate = useNavigate();

  const fetchProjects = useCallback(async () => {
    try {
      setError("");
      const data = await projectService.getAllProjects();
      setProjects(data);
    } catch {
      setError("Unable to load projects.");
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    fetchProjects();
  }, [fetchProjects]);

  const handleOpenCreate = () => {
    setSelectedProject(null);
    setName("");
    setDescription("");
    setError("");
    setOpen(true);
  };

  const handleOpenEdit = (project: ProjectResponseDto) => {
    setSelectedProject(project);
    setName(project.name);
    setDescription(project.description);
    setError("");
    setOpen(true);
  };

  const handleSaveProject = async () => {
    if (!name.trim()) {
      setError("Project name is required.");
      return;
    }

    try {
      setSaving(true);
      setError("");

      const data = {
        name: name.trim(),
        description: description.trim(),
      };

      if (selectedProject) {
        await projectService.updateProject(selectedProject.id, data);
      } else {
        await projectService.createProject(data);
      }

      setOpen(false);
      setSelectedProject(null);
      setName("");
      setDescription("");

      await fetchProjects();
    } catch {
      setError(
        selectedProject
          ? "Unable to update project."
          : "Unable to create project."
      );
    } finally {
      setSaving(false);
    }
  };

  const handleDeleteProject = async () => {
    if (!selectedProject) return;

    try {
      setSaving(true);
      setError("");

      await projectService.deleteProject(selectedProject.id);

      setDeleteOpen(false);
      setSelectedProject(null);

      await fetchProjects();
    } catch {
      setError("Unable to delete project.");
    } finally {
      setSaving(false);
    }
  };

  return (
    <Box sx={{ display: "flex", minHeight: "100vh", bgcolor: "#F7F6F1" }}>
      <Sidebar />

      <Box
        component="main"
        sx={{ flexGrow: 1, minWidth: 0, p: { xs: 3, md: 4 } }}
      >
        <Topbar />

        <Box
          sx={{
            display: "flex",
            justifyContent: "space-between",
            alignItems: "center",
            mb: 4,
            gap: 2,
            flexWrap: "wrap",
          }}
        >
          <Box>
            <Typography
              sx={{
                fontFamily: "Manrope, sans-serif",
                fontSize: 26,
                fontWeight: 800,
                color: "#292923",
              }}
            >
              Projects
            </Typography>

            <Typography sx={{ fontSize: 14, color: "#77766D", mt: 0.5 }}>
              Manage and track your workspace projects.
            </Typography>
          </Box>

          <Button
            variant="contained"
            startIcon={<AddOutlinedIcon />}
            onClick={handleOpenCreate}
            sx={{
              bgcolor: "#68745B",
              "&:hover": { bgcolor: "#56634A" },
              borderRadius: "8px",
              textTransform: "none",
              fontWeight: 600,
              px: 2.5,
            }}
          >
            New Project
          </Button>
        </Box>

        {error && (
          <Alert severity="error" sx={{ mb: 3 }} onClose={() => setError("")}>
            {error}
          </Alert>
        )}

        {loading ? (
          <Box sx={{ display: "flex", justifyContent: "center", py: 8 }}>
            <CircularProgress sx={{ color: "#68745B" }} />
          </Box>
        ) : projects.length === 0 ? (
          <Box
            sx={{
              textAlign: "center",
              py: 8,
              px: 3,
              bgcolor: "#FFFFFF",
              border: "1px solid #E6E3DA",
              borderRadius: "12px",
            }}
          >
            <Typography
              sx={{
                fontFamily: "Manrope, sans-serif",
                fontSize: 18,
                fontWeight: 700,
                color: "#292923",
                mb: 1,
              }}
            >
              No projects yet
            </Typography>

            <Typography sx={{ fontSize: 14, color: "#77766D" }}>
              Create your first project to get started.
            </Typography>
          </Box>
        ) : (
          <Box
            sx={{
              display: "grid",
              gridTemplateColumns: {
                xs: "1fr",
                sm: "repeat(2, 1fr)",
                xl: "repeat(3, 1fr)",
              },
              gap: 2.5,
            }}
          >
            {projects.map((project) => (
              <Card
                key={project.id}
                elevation={0}
                sx={{
                  border: "1px solid #E6E3DA",
                  borderRadius: "12px",
                  bgcolor: "#FFFFFF",
                  transition: "all 0.2s ease",
                  "&:hover": {
                    borderColor: "#A99F8D",
                    boxShadow: "0 4px 16px rgba(41, 41, 35, 0.06)",
                  },
                }}
              >
                <CardContent sx={{ p: 2.5 }}>
                  <Box
                    sx={{
                      display: "flex",
                      justifyContent: "space-between",
                      alignItems: "flex-start",
                    }}
                  >
                    <Typography
                      sx={{
                        fontFamily: "Manrope, sans-serif",
                        fontSize: 17,
                        fontWeight: 700,
                        color: "#292923",
                        mb: 1,
                        wordBreak: "break-word",
                      }}
                    >
                      {project.name}
                    </Typography>

                    <Box sx={{ display: "flex", ml: 1 }}>
                      <Tooltip title="Edit project">
                        <IconButton
                          size="small"
                          onClick={() => handleOpenEdit(project)}
                          sx={{ color: "#68745B" }}
                        >
                          <EditOutlinedIcon fontSize="small" />
                        </IconButton>
                      </Tooltip>

                      <Tooltip title="Delete project">
                        <IconButton
                          size="small"
                          onClick={() => {
                            setSelectedProject(project);
                            setDeleteOpen(true);
                            setError("");
                          }}
                          sx={{ color: "#BD8068" }}
                        >
                          <DeleteOutlineOutlinedIcon fontSize="small" />
                        </IconButton>
                      </Tooltip>
                    </Box>
                  </Box>

                  <Typography
                    sx={{
                      fontSize: 13,
                      color: "#77766D",
                      minHeight: 40,
                      wordBreak: "break-word",
                    }}
                  >
                    {project.description || "No description provided."}
                  </Typography>

                  <Typography
                    sx={{ fontSize: 11, color: "#A99F8D", mt: 2, mb: 2 }}
                  >
                    Created on{" "}
                    {new Date(project.createdAt).toLocaleDateString()}
                  </Typography>

                  <Button
                    fullWidth
                    variant="outlined"
                    startIcon={<VisibilityOutlinedIcon />}
                    onClick={() => navigate(`/projects/${project.id}`)}
                    sx={{
                      color: "#68745B",
                      borderColor: "#68745B",
                      borderRadius: "8px",
                      textTransform: "none",
                      fontWeight: 600,
                      "&:hover": {
                        borderColor: "#56634A",
                        bgcolor: "#DCE3D4",
                      },
                    }}
                  >
                    View details
                  </Button>
                </CardContent>
              </Card>
            ))}
          </Box>
        )}
      </Box>

      {/* Create / Edit Dialog */}
      <Dialog
        open={open}
        onClose={() => !saving && setOpen(false)}
        fullWidth
        maxWidth="sm"
      >
        <DialogTitle
          sx={{
            fontFamily: "Manrope, sans-serif",
            fontWeight: 800,
            color: "#292923",
          }}
        >
          {selectedProject ? "Edit Project" : "Create New Project"}
        </DialogTitle>

        <DialogContent>
          <TextField
            autoFocus
            fullWidth
            required
            label="Project Name"
            value={name}
            onChange={(e) => setName(e.target.value)}
            margin="normal"
          />

          <TextField
            fullWidth
            multiline
            rows={4}
            label="Description"
            value={description}
            onChange={(e) => setDescription(e.target.value)}
            margin="normal"
          />
        </DialogContent>

        <DialogActions sx={{ px: 3, pb: 2.5 }}>
          <Button
            onClick={() => setOpen(false)}
            disabled={saving}
            sx={{ color: "#77766D", textTransform: "none" }}
          >
            Cancel
          </Button>

          <Button
            variant="contained"
            onClick={handleSaveProject}
            disabled={saving || !name.trim()}
            sx={{
              bgcolor: "#68745B",
              "&:hover": { bgcolor: "#56634A" },
              textTransform: "none",
            }}
          >
            {saving ? (
              <CircularProgress size={22} color="inherit" />
            ) : selectedProject ? (
              "Save Changes"
            ) : (
              "Create Project"
            )}
          </Button>
        </DialogActions>
      </Dialog>

      {/* Delete Confirmation Dialog */}
      <Dialog
        open={deleteOpen}
        onClose={() => !saving && setDeleteOpen(false)}
        maxWidth="xs"
        fullWidth
      >
        <DialogTitle
          sx={{
            fontFamily: "Manrope, sans-serif",
            fontWeight: 800,
            color: "#292923",
          }}
        >
          Delete Project?
        </DialogTitle>

        <DialogContent>
          <Typography sx={{ fontSize: 14, color: "#77766D" }}>
            Are you sure you want to delete{" "}
            <strong>{selectedProject?.name}</strong>? This action cannot be
            undone.
          </Typography>
        </DialogContent>

        <DialogActions sx={{ px: 3, pb: 2.5 }}>
          <Button
            onClick={() => setDeleteOpen(false)}
            disabled={saving}
            sx={{ color: "#77766D", textTransform: "none" }}
          >
            Cancel
          </Button>

          <Button
            variant="contained"
            color="error"
            onClick={handleDeleteProject}
            disabled={saving}
            sx={{ textTransform: "none" }}
          >
            {saving ? (
              <CircularProgress size={22} color="inherit" />
            ) : (
              "Delete"
            )}
          </Button>
        </DialogActions>
      </Dialog>
    </Box>
  );
}

export default ProjectsPage;
