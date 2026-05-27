import { Card, Typography } from '@mui/material';
import { quoteCardSx, quoteTextSx } from './QuoteCard.styles';

interface QuoteCardProps {
  text: string;
}

export default function QuoteCard({ text }: QuoteCardProps) {
  return (
    <Card sx={quoteCardSx} elevation={0}>
      <Typography sx={quoteTextSx}>"{text}"</Typography>
    </Card>
  );
}
