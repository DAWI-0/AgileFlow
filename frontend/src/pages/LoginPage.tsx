
import { useState, type FormEvent } from "react";
import { Link, useLocation, useNavigate } from "react-router-dom";
import { useAuth } from "../context/AuthContext";

import {
  Alert,
  Box,
  Button,
  Divider,
  IconButton,
  InputAdornment,
  Paper,
  TextField,
  Typography,
} from "@mui/material";

import EmailOutlinedIcon from "@mui/icons-material/EmailOutlined";
import LockOutlinedIcon from "@mui/icons-material/LockOutlined";
import VisibilityOutlinedIcon from "@mui/icons-material/VisibilityOutlined";
import VisibilityOffOutlinedIcon from "@mui/icons-material/VisibilityOffOutlined";
import ArrowForwardRoundedIcon from "@mui/icons-material/ArrowForwardRounded";

import { login } from "../services/authService";

function LoginPage() {
  const navigate = useNavigate();
  const location = useLocation();
  const { login: authenticate } = useAuth();
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [showPassword, setShowPassword] = useState(false);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");

  const successMessage = location.state?.message;

  const handleSubmit = async (event: FormEvent<HTMLFormElement>) => {
  event.preventDefault();
  setError("");
  setLoading(true);

  try {
    const response = await login({ email, password });

    authenticate(response);

    navigate("/dashboard", { replace: true });
  } catch (err: any) {
    setError(
      err.response?.data?.message ||
      "Unable to sign in. Please check your credentials."
    );
  } finally {
    setLoading(false);
  }
};

  const fieldStyles = {
    "& .MuiOutlinedInput-root": {
      borderRadius: "10px",
      backgroundColor: "#FFFFFF",
      "& fieldset": {
        borderColor: "#E6E3DA",
      },
      "&:hover fieldset": {
        borderColor: "#A99F8D",
      },
      "&.Mui-focused fieldset": {
        borderColor: "#68745B",
      },
    },
    "& .MuiInputLabel-root.Mui-focused": {
      color: "#68745B",
    },
  };

  return (
    <Box
      sx={{
        minHeight: "100vh",
        display: "flex",
        alignItems: "center",
        justifyContent: "center",
        bgcolor: "#F7F6F1",
        px: 2,
        py: 4,
        fontFamily: "Inter, sans-serif",
      }}
    >
      <Paper
        elevation={0}
        sx={{
          width: "100%",
          maxWidth: 440,
          p: { xs: 3, sm: 5 },
          border: "1px solid #E6E3DA",
          borderRadius: "16px",
          backgroundColor: "#FFFFFF",
        }}
      >
        <Box sx={{ textAlign: "center", mb: 4 }}>
          <Box
            sx={{
              width: 54,
              height: 54,
              bgcolor: "#68745B",
              color: "#FFFFFF",
              borderRadius: "14px",
              display: "flex",
              alignItems: "center",
              justifyContent: "center",
              mx: "auto",
              mb: 2.5,
              fontSize: 25,
              fontWeight: 800,
              fontFamily: "Manrope, sans-serif",
            }}
          >
            A
          </Box>

          <Typography
            sx={{
              fontSize: 28,
              fontWeight: 750,
              color: "#292923",
              fontFamily: "Manrope, sans-serif",
              mb: 1,
            }}
          >
            Welcome back
          </Typography>

          <Typography sx={{ fontSize: 14, color: "#77766D" }}>
            Sign in to continue to your workspace
          </Typography>
        </Box>

        {successMessage && (
          <Alert severity="success" sx={{ mb: 3, borderRadius: 2 }}>
            {successMessage}
          </Alert>
        )}

        {error && (
          <Alert severity="error" sx={{ mb: 3, borderRadius: 2 }}>
            {error}
          </Alert>
        )}

        <Box
          component="form"
          onSubmit={handleSubmit}
          sx={{ display: "flex", flexDirection: "column", gap: 2.5 }}
        >
          <TextField
            fullWidth
            label="Email address"
            type="email"
            placeholder="you@example.com"
            value={email}
            onChange={(e) => setEmail(e.target.value)}
            required
            sx={fieldStyles}
            slotProps={{
              input: {
                startAdornment: (
                  <InputAdornment position="start">
                    <EmailOutlinedIcon sx={{ color: "#A99F8D" }} />
                  </InputAdornment>
                ),
              },
            }}
          />

          <TextField
            fullWidth
            label="Password"
            type={showPassword ? "text" : "password"}
            placeholder="Enter your password"
            value={password}
            onChange={(e) => setPassword(e.target.value)}
            required
            sx={fieldStyles}
            slotProps={{
              input: {
                startAdornment: (
                  <InputAdornment position="start">
                    <LockOutlinedIcon sx={{ color: "#A99F8D" }} />
                  </InputAdornment>
                ),
                endAdornment: (
                  <InputAdornment position="end">
                    <IconButton
                      onClick={() => setShowPassword(!showPassword)}
                      edge="end"
                      sx={{ color: "#77766D" }}
                    >
                      {showPassword ? (
                        <VisibilityOffOutlinedIcon />
                      ) : (
                        <VisibilityOutlinedIcon />
                      )}
                    </IconButton>
                  </InputAdornment>
                ),
              },
            }}
          />

          <Box sx={{ display: "flex", justifyContent: "flex-end" }}>
            <Typography
              component={Link}
              to="/forgot-password"
              sx={{
                color: "#68745B",
                textDecoration: "none",
                fontSize: 13,
                fontWeight: 600,
                "&:hover": { color: "#56634A" },
              }}
            >
              Forgot password?
            </Typography>
          </Box>

          <Button
            fullWidth
            variant="contained"
            type="submit"
            disabled={loading}
            endIcon={<ArrowForwardRoundedIcon />}
            sx={{
              py: 1.5,
              mt: 0.5,
              borderRadius: "10px",
              bgcolor: "#68745B",
              color: "#FFFFFF",
              textTransform: "none",
              fontSize: 15,
              fontWeight: 650,
              boxShadow: "none",
              "&:hover": {
                bgcolor: "#56634A",
                boxShadow: "none",
              },
            }}
          >
            {loading ? "Signing in..." : "Sign in"}
          </Button>
        </Box>

        <Divider sx={{ my: 3, borderColor: "#E6E3DA" }} />

        <Typography
          sx={{
            textAlign: "center",
            fontSize: 13,
            color: "#77766D",
          }}
        >
          Don't have an account?{" "}
          <Box
            component={Link}
            to="/register"
            sx={{
              color: "#68745B",
              fontWeight: 700,
              textDecoration: "none",
              "&:hover": { color: "#56634A" },
            }}
          >
            Create account
          </Box>
        </Typography>
      </Paper>
    </Box>
  );
}

export default LoginPage;
