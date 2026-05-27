import { useState, useCallback, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { Box, CircularProgress, Typography, Button, Chip } from '@mui/material';
import PersonIcon from '@mui/icons-material/Person';
import { useGameMode } from '../context/GameModeContext';
import { useUser } from '../context/UserContext';
import { useToast } from '../components/Toast';
import { gameApi } from '../services/gameApi';
import { GameMode, GameQuestion, GameAnswerResult } from '../types';
import QuoteCard from '../components/QuoteCard';
import BinaryOptions from '../components/BinaryOptions';
import MultipleChoiceOptions from '../components/MultipleChoiceOptions';
import FeedbackMessage from '../components/FeedbackMessage';
import NextButton from '../components/NextButton';
import { pageContainerSx, loadingContainerSx, errorContainerSx } from './MainPage.styles';

export default function MainPage() {
  const { mode } = useGameMode();
  const { currentUser, isLoading: userLoading } = useUser();
  const { showToast } = useToast();
  const navigate = useNavigate();
  const [question, setQuestion] = useState<GameQuestion | null>(null);
  const [result, setResult] = useState<GameAnswerResult | null>(null);
  const [loading, setLoading] = useState(true);
  const [submitting, setSubmitting] = useState(false);

  useEffect(() => {
    if (!userLoading && !currentUser) {
      navigate('/select-user');
    }
  }, [userLoading, currentUser, navigate]);

  const fetchQuestion = useCallback(async () => {
    if (!currentUser) return;
    setLoading(true);
    setResult(null);
    try {
      const q = await gameApi.getNextQuestion(currentUser.id, mode);
      setQuestion(q);
    } catch (err) {
      showToast(err instanceof Error ? err.message : 'Failed to load question');
      setQuestion(null);
    } finally {
      setLoading(false);
    }
  }, [mode, showToast, currentUser]);

  useEffect(() => {
    fetchQuestion();
  }, [fetchQuestion]);

  const handleAnswer = async (selectedAnswer: string) => {
    if (!question || submitting || !currentUser) return;
    setSubmitting(true);
    try {
      const idempotencyKey = crypto.randomUUID();
      const answerResult = await gameApi.submitAnswer(
        {
          userId: currentUser.id,
          quoteId: question.quoteId,
          selectedAnswer,
          mode,
          suggestedAuthor: mode === GameMode.Binary ? question.options[0] : undefined,
        },
        idempotencyKey
      );
      setResult(answerResult);
    } catch (err) {
      showToast(err instanceof Error ? err.message : 'Failed to submit answer');
    } finally {
      setSubmitting(false);
    }
  };

  const handleNext = () => {
    fetchQuestion();
  };

  useEffect(() => {
    const handleKeyDown = (e: KeyboardEvent) => {
      if (e.key === 'Enter' && result) {
        handleNext();
      }
    };
    document.addEventListener('keydown', handleKeyDown);
    return () => document.removeEventListener('keydown', handleKeyDown);
  }, [result]);

  if (userLoading || !currentUser) {
    return (
      <Box sx={pageContainerSx}>
        <Box sx={loadingContainerSx}>
          <CircularProgress color="secondary" />
        </Box>
      </Box>
    );
  }

  if (loading) {
    return (
      <Box sx={pageContainerSx}>
        <Box sx={loadingContainerSx}>
          <CircularProgress color="secondary" />
        </Box>
      </Box>
    );
  }

  if (!question) {
    return (
      <Box sx={pageContainerSx}>
        <Box sx={errorContainerSx}>
          <Typography>Could not load a question.</Typography>
          <Button
            variant="contained"
            color="secondary"
            onClick={fetchQuestion}
            sx={{ mt: 2 }}
          >
            Try Again
          </Button>
        </Box>
      </Box>
    );
  }

  return (
    <Box sx={pageContainerSx}>
      <Chip
        icon={<PersonIcon />}
        label={`Playing as: ${currentUser.username}`}
        size="small"
        sx={{ mb: 2, alignSelf: 'flex-end' }}
      />
      <QuoteCard text={question.quoteText} />

      {!result && mode === GameMode.Binary && (
        <BinaryOptions
          suggestedAuthor={question.options[0]}
          onAnswer={handleAnswer}
          disabled={submitting}
        />
      )}

      {!result && mode === GameMode.MultipleChoice && (
        <MultipleChoiceOptions
          options={question.options}
          onAnswer={handleAnswer}
          disabled={submitting}
        />
      )}

      {submitting && (
        <Box sx={loadingContainerSx}>
          <CircularProgress color="secondary" size={30} />
        </Box>
      )}

      {result && (
        <>
          <FeedbackMessage isCorrect={result.isCorrect} correctAnswer={result.correctAnswer} />
          <NextButton onClick={handleNext} />
        </>
      )}
    </Box>
  );
}
