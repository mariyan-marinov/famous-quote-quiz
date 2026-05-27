import { Alert, Box, Typography } from '@mui/material';

interface FeedbackMessageProps {
  isCorrect: boolean;
  correctAnswer: string;
}

export default function FeedbackMessage({ isCorrect, correctAnswer }: FeedbackMessageProps) {
  return (
    <Box sx={{ mt: 3 }}>
      <Alert
        severity={isCorrect ? 'success' : 'error'}
        sx={{ borderRadius: 3, mb: 1 }}
      >
        <Typography sx={{ fontWeight: 600 }}>
          {isCorrect ? 'Correct!' : 'Sorry, you are wrong!'}
        </Typography>
        <Typography variant="body2" sx={{ mt: 0.5 }}>
          The right answer is: <strong>{correctAnswer}</strong>
        </Typography>
      </Alert>
    </Box>
  );
}
