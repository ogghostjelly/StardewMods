using System.Collections.Generic;
using StardewValley.Menus;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using StardewValley.BellsAndWhistles;
using System;
using System.Linq;
using StardewValley;
using OGJTransactions.Framework.Models;
using System.Text;

namespace OGJTransactions.Framework.Test
{
    public class TransactionLog : IClickableMenu
    {
        public const int transactionsPerPage = 6;

        public const int region_forwardButton = 101;

        public const int region_backButton = 102;

        public const int region_rewardBox = 103;

        public const int region_cancelTransactionButton = 104;

        private List<List<Transaction>> pages;

        public List<ClickableComponent> transactionLogButtons;

        private int currentPage;

        private int transactionPage = -1;

        public ClickableTextureComponent forwardButton;

        public ClickableTextureComponent backButton;

        public ClickableTextureComponent rewardBox;

        public ClickableTextureComponent cancelTransactionButton;

        protected Transaction _shownTransaction;

        protected List<string> _objectiveText;

        protected float _contentHeight;

        protected float _scissorRectHeight;

        public float scrollAmount;

        public ClickableTextureComponent upArrow;

        public ClickableTextureComponent downArrow;

        public ClickableTextureComponent scrollBar;

        private bool scrolling;

        public Rectangle scrollBarBounds;

        private string hoverText = "";

        private readonly Farmer viewingPlayer;

        public TransactionLog(Farmer viewingPlayer)
            : base(0, 0, 0, 0, showUpperRightCloseButton: true)
        {
            this.viewingPlayer = viewingPlayer;

            Game1.playSound("bigSelect");
            PaginateTransactions();
            width = 832;
            height = 576;
            if (LocalizedContentManager.CurrentLanguageCode == LocalizedContentManager.LanguageCode.ko || LocalizedContentManager.CurrentLanguageCode == LocalizedContentManager.LanguageCode.fr)
            {
                height += 64;
            }
            Vector2 topLeft = Utility.getTopLeftPositionForCenteringOnScreen(width, height);
            xPositionOnScreen = (int)topLeft.X;
            yPositionOnScreen = (int)topLeft.Y + 32;
            transactionLogButtons = new List<ClickableComponent>();
            for (int i = 0; i < transactionsPerPage; i++)
            {
                transactionLogButtons.Add(new ClickableComponent(new Rectangle(xPositionOnScreen + 16, yPositionOnScreen + 16 + i * ((height - 32) / transactionsPerPage), width - 32, (height - 32) / transactionsPerPage + 4), string.Concat(i))
                {
                    myID = i,
                    downNeighborID = -7777,
                    upNeighborID = ((i > 0) ? (i - 1) : (-1)),
                    rightNeighborID = -7777,
                    leftNeighborID = -7777,
                    fullyImmutable = true
                });
            }
            upperRightCloseButton = new ClickableTextureComponent(new Rectangle(xPositionOnScreen + width - 20, yPositionOnScreen - 8, 48, 48), Game1.mouseCursors, new Rectangle(337, 494, 12, 12), 4f);
            backButton = new ClickableTextureComponent(new Rectangle(xPositionOnScreen - 64, yPositionOnScreen + 8, 48, 44), Game1.mouseCursors, new Rectangle(352, 495, 12, 11), 4f)
            {
                myID = region_backButton,
                rightNeighborID = -7777
            };
            forwardButton = new ClickableTextureComponent(new Rectangle(xPositionOnScreen + width + 64 - 48, yPositionOnScreen + height - 48, 48, 44), Game1.mouseCursors, new Rectangle(365, 495, 12, 11), 4f)
            {
                myID = region_forwardButton
            };
            rewardBox = new ClickableTextureComponent(new Rectangle(xPositionOnScreen + width / 2 - 80, yPositionOnScreen + height - 32 - 96, 96, 96), Game1.mouseCursors, new Rectangle(293, 360, 24, 24), 4f, drawShadow: true)
            {
                myID = region_rewardBox
            };
            cancelTransactionButton = new ClickableTextureComponent(new Rectangle(xPositionOnScreen + 4, yPositionOnScreen + height + 4, 48, 48), Game1.mouseCursors, new Rectangle(322, 498, 12, 12), 4f, drawShadow: true)
            {
                myID = region_cancelTransactionButton
            };
            int scrollbar_x = xPositionOnScreen + width + 16;
            upArrow = new ClickableTextureComponent(new Rectangle(scrollbar_x, yPositionOnScreen + 96, 44, 48), Game1.mouseCursors, new Rectangle(421, 459, 11, 12), 4f);
            downArrow = new ClickableTextureComponent(new Rectangle(scrollbar_x, yPositionOnScreen + height - 64, 44, 48), Game1.mouseCursors, new Rectangle(421, 472, 11, 12), 4f);
            scrollBarBounds = default;
            scrollBarBounds.X = upArrow.bounds.X + 12;
            scrollBarBounds.Width = 24;
            scrollBarBounds.Y = upArrow.bounds.Y + upArrow.bounds.Height + 4;
            scrollBarBounds.Height = downArrow.bounds.Y - 4 - scrollBarBounds.Y;
            scrollBar = new ClickableTextureComponent(new Rectangle(scrollBarBounds.X, scrollBarBounds.Y, 24, 40), Game1.mouseCursors, new Rectangle(435, 463, transactionsPerPage, 10), 4f);
            if (Game1.options.SnappyMenus)
            {
                populateClickableComponentList();
                snapToDefaultClickableComponent();
            }
        }

        protected override void customSnapBehavior(int direction, int oldRegion, int oldID)
        {
            if (oldID >= 0 && oldID < transactionsPerPage && transactionPage == -1)
            {
                switch (direction)
                {
                    case 2:
                        if (oldID < 5 && pages[currentPage].Count - 1 > oldID)
                        {
                            currentlySnappedComponent = getComponentWithID(oldID + 1);
                        }
                        break;
                    case 1:
                        if (currentPage < pages.Count - 1)
                        {
                            currentlySnappedComponent = getComponentWithID(region_forwardButton);
                            currentlySnappedComponent.leftNeighborID = oldID;
                        }
                        break;
                    case 3:
                        if (currentPage > 0)
                        {
                            currentlySnappedComponent = getComponentWithID(region_backButton);
                            currentlySnappedComponent.rightNeighborID = oldID;
                        }
                        break;
                }
            }
            else if (oldID == region_backButton)
            {
                if (transactionPage != -1)
                {
                    return;
                }
                currentlySnappedComponent = getComponentWithID(0);
            }
            snapCursorToCurrentSnappedComponent();
        }

        public override void snapToDefaultClickableComponent()
        {
            currentlySnappedComponent = getComponentWithID(0);
            snapCursorToCurrentSnappedComponent();
        }

        public override void receiveGamePadButton(Buttons b)
        {
            if (b == Buttons.RightTrigger && transactionPage == -1 && currentPage < pages.Count - 1)
            {
                NonTransactionPageForwardButton();
            }
            else if (b == Buttons.LeftTrigger && transactionPage == -1 && currentPage > 0)
            {
                NonTransactionPageBackButton();
            }
        }

        private void PaginateTransactions()
        {
            pages = new List<List<Transaction>>();
            var transactions = TransactionUtils.GetTransactions(this.viewingPlayer);
            for (int i = transactions.Count - 1; i >= 0; i--)
            {
                int which2 = transactions.Count - 1 - i;
                while (pages.Count <= which2 / transactionsPerPage)
                {
                    pages.Add(new List<Transaction>());
                }
                pages[which2 / transactionsPerPage].Add(transactions[i]);
            }
            if (pages.Count == 0)
            {
                pages.Add(new List<Transaction>());
            }
            currentPage = Math.Min(Math.Max(currentPage, 0), pages.Count - 1);
            transactionPage = -1;
        }

        public bool NeedsScroll()
        {
            if (transactionPage != -1)
            {
                return _contentHeight > _scissorRectHeight;
            }
            return false;
        }

        public override void receiveScrollWheelAction(int direction)
        {
            if (NeedsScroll())
            {
                float new_scroll = scrollAmount - (float)(Math.Sign(direction) * 64 / 2);
                if (new_scroll < 0f)
                {
                    new_scroll = 0f;
                }
                if (new_scroll > _contentHeight - _scissorRectHeight)
                {
                    new_scroll = _contentHeight - _scissorRectHeight;
                }
                if (scrollAmount != new_scroll)
                {
                    scrollAmount = new_scroll;
                    Game1.playSound("shiny4");
                    SetScrollBarFromAmount();
                }
            }
            base.receiveScrollWheelAction(direction);
        }

        public override void receiveRightClick(int x, int y, bool playSound = true)
        {
        }

        public override void performHoverAction(int x, int y)
        {
            hoverText = "";
            base.performHoverAction(x, y);
            if (transactionPage == -1)
            {
                for (int i = 0; i < transactionLogButtons.Count; i++)
                {
                    if (pages.Count > 0 && pages[0].Count > i && transactionLogButtons[i].containsPoint(x, y) && !transactionLogButtons[i].containsPoint(Game1.getOldMouseX(), Game1.getOldMouseY()))
                    {
                        Game1.playSound("Cowboy_gunshot");
                    }
                }
            }
            forwardButton.tryHover(x, y, 0.2f);
            backButton.tryHover(x, y, 0.2f);
            cancelTransactionButton.tryHover(x, y, 0.2f);
            if (NeedsScroll())
            {
                upArrow.tryHover(x, y);
                downArrow.tryHover(x, y);
                scrollBar.tryHover(x, y);
                _ = scrolling;
            }
        }

        public override void receiveKeyPress(Keys key)
        {
            if (Game1.isAnyGamePadButtonBeingPressed() && transactionPage != -1 && Game1.options.doesInputListContain(Game1.options.menuButton, key))
            {
                ExitTransactionPage();
            }
            else
            {
                base.receiveKeyPress(key);
            }
            if (Game1.options.doesInputListContain(Game1.options.journalButton, key) && readyToClose())
            {
                Game1.exitActiveMenu();
                Game1.playSound("bigDeSelect");
            }
        }

        private void NonTransactionPageForwardButton()
        {
            currentPage++;
            Game1.playSound("shwip");
            if (Game1.options.SnappyMenus && currentPage == pages.Count - 1)
            {
                currentlySnappedComponent = getComponentWithID(0);
                snapCursorToCurrentSnappedComponent();
            }
        }

        private void NonTransactionPageBackButton()
        {
            currentPage--;
            Game1.playSound("shwip");
            if (Game1.options.SnappyMenus && currentPage == 0)
            {
                currentlySnappedComponent = getComponentWithID(0);
                snapCursorToCurrentSnappedComponent();
            }
        }

        public override void leftClickHeld(int x, int y)
        {
            if (!GameMenu.forcePreventClose)
            {
                base.leftClickHeld(x, y);
                if (scrolling)
                {
                    SetScrollFromY(y);
                }
            }
        }

        public override void releaseLeftClick(int x, int y)
        {
            if (!GameMenu.forcePreventClose)
            {
                base.releaseLeftClick(x, y);
                scrolling = false;
            }
        }

        public virtual void SetScrollFromY(int y)
        {
            int y2 = scrollBar.bounds.Y;
            float percentage2 = (float)(y - scrollBarBounds.Y) / (float)(scrollBarBounds.Height - scrollBar.bounds.Height);
            percentage2 = Utility.Clamp(percentage2, 0f, 1f);
            scrollAmount = percentage2 * (_contentHeight - _scissorRectHeight);
            SetScrollBarFromAmount();
            if (y2 != scrollBar.bounds.Y)
            {
                Game1.playSound("shiny4");
            }
        }

        public void UpArrowPressed()
        {
            upArrow.scale = upArrow.baseScale;
            scrollAmount -= 64f;
            if (scrollAmount < 0f)
            {
                scrollAmount = 0f;
            }
            SetScrollBarFromAmount();
        }

        public void DownArrowPressed()
        {
            downArrow.scale = downArrow.baseScale;
            scrollAmount += 64f;
            if (scrollAmount > _contentHeight - _scissorRectHeight)
            {
                scrollAmount = _contentHeight - _scissorRectHeight;
            }
            SetScrollBarFromAmount();
        }

        private void SetScrollBarFromAmount()
        {
            if (!NeedsScroll())
            {
                scrollAmount = 0f;
                return;
            }
            if (scrollAmount < 8f)
            {
                scrollAmount = 0f;
            }
            if (scrollAmount > _contentHeight - _scissorRectHeight - 8f)
            {
                scrollAmount = _contentHeight - _scissorRectHeight;
            }
            scrollBar.bounds.Y = (int)((float)scrollBarBounds.Y + (float)(scrollBarBounds.Height - scrollBar.bounds.Height) / Math.Max(1f, _contentHeight - _scissorRectHeight) * scrollAmount);
        }

        public override void applyMovementKey(int direction)
        {
            base.applyMovementKey(direction);
            if (NeedsScroll())
            {
                switch (direction)
                {
                    case 0:
                        UpArrowPressed();
                        break;
                    case 2:
                        DownArrowPressed();
                        break;
                }
            }
        }

        public override void receiveLeftClick(int x, int y, bool playSound = true)
        {
            base.receiveLeftClick(x, y, playSound);
            if (Game1.activeClickableMenu == null)
            {
                return;
            }
            if (transactionPage == -1)
            {
                for (int i = 0; i < transactionLogButtons.Count; i++)
                {
                    if (pages.Count > 0 && pages[currentPage].Count > i && transactionLogButtons[i].containsPoint(x, y))
                    {
                        Game1.playSound("smallSelect");
                        transactionPage = i;
                        _shownTransaction = pages[currentPage][i];
                        _objectiveText = _shownTransaction.GetNotes().ToList();
                        scrollAmount = 0f;
                        SetScrollBarFromAmount();
                        if (Game1.options.SnappyMenus)
                        {
                            currentlySnappedComponent = getComponentWithID(region_backButton);
                            currentlySnappedComponent.rightNeighborID = -7777;
                            currentlySnappedComponent.downNeighborID = -1;
                            snapCursorToCurrentSnappedComponent();
                        }
                        return;
                    }
                }
                if (currentPage < pages.Count - 1 && forwardButton.containsPoint(x, y))
                {
                    NonTransactionPageForwardButton();
                    return;
                }
                if (currentPage > 0 && backButton.containsPoint(x, y))
                {
                    NonTransactionPageBackButton();
                    return;
                }
                Game1.playSound("bigDeSelect");
                exitThisMenu();
                return;
            }
            Transaction transaction = _shownTransaction;
            if (!NeedsScroll() || backButton.containsPoint(x, y))
            {
                ExitTransactionPage();
            }
            if (NeedsScroll())
            {
                if (downArrow.containsPoint(x, y) && scrollAmount < _contentHeight - _scissorRectHeight)
                {
                    DownArrowPressed();
                    Game1.playSound("shwip");
                }
                else if (upArrow.containsPoint(x, y) && scrollAmount > 0f)
                {
                    UpArrowPressed();
                    Game1.playSound("shwip");
                }
                else if (scrollBar.containsPoint(x, y))
                {
                    scrolling = true;
                }
                else if (scrollBarBounds.Contains(x, y))
                {
                    scrolling = true;
                }
                else if (!downArrow.containsPoint(x, y) && x > xPositionOnScreen + width && x < xPositionOnScreen + width + 128 && y > yPositionOnScreen && y < yPositionOnScreen + height)
                {
                    scrolling = true;
                    leftClickHeld(x, y);
                    releaseLeftClick(x, y);
                }
            }
        }

        public void ExitTransactionPage()
        {
            transactionPage = -1;
            PaginateTransactions();
            Game1.playSound("shwip");
            if (Game1.options.SnappyMenus)
            {
                snapToDefaultClickableComponent();
            }
        }

        public override void draw(SpriteBatch b)
        {
            b.Draw(Game1.fadeToBlackRect, Game1.graphics.GraphicsDevice.Viewport.Bounds, Color.Black * 0.75f);
            SpriteText.drawStringWithScrollCenteredAt(b, viewingPlayer.Name, xPositionOnScreen + base.width / 2, yPositionOnScreen - 64);
            IClickableMenu.drawTextureBox(b, Game1.mouseCursors, new Rectangle(384, 373, 18, 18), xPositionOnScreen, yPositionOnScreen, base.width, height, Color.White, 4f);
            
            if (transactionPage == -1)
            {
                for (int k = 0; k < transactionLogButtons.Count; k++)
                {
                    if (pages.Any() && pages[currentPage].Count() > k)
                    {
                        IClickableMenu.drawTextureBox(b, Game1.mouseCursors, new Rectangle(384, 396, 15, 15), transactionLogButtons[k].bounds.X, transactionLogButtons[k].bounds.Y, transactionLogButtons[k].bounds.Width, transactionLogButtons[k].bounds.Height, transactionLogButtons[k].containsPoint(Game1.getOldMouseX(), Game1.getOldMouseY()) ? Color.Wheat : Color.White, 4f, false);
                        SpriteText.drawString(b, pages[currentPage][k].GetTitle(), transactionLogButtons[k].bounds.X + 24 + 4, transactionLogButtons[k].bounds.Y + 20);
                    }
                }
            }
            else
            {
                SpriteText.drawStringHorizontallyCenteredAt(b, _shownTransaction.GetTitle(), xPositionOnScreen + base.width / 2, yPositionOnScreen + 32);

                string description = $"{_shownTransaction.Time.ToFullString()}\n\n{_shownTransaction.GetMoneySummary()}";

                description = Game1.parseText(description, Game1.dialogueFont, base.width - 128);
                Rectangle cached_scissor_rect = b.GraphicsDevice.ScissorRectangle;
                Vector2 description_size = Game1.dialogueFont.MeasureString(description);
                Rectangle scissor_rect = default;
                scissor_rect.X = xPositionOnScreen + 32;
                scissor_rect.Y = yPositionOnScreen + 96;
                scissor_rect.Height = yPositionOnScreen + height - 32 - scissor_rect.Y;
                scissor_rect.Width = base.width - 64;
                _scissorRectHeight = scissor_rect.Height;
                scissor_rect = Utility.ConstrainScissorRectToScreen(scissor_rect);
                b.End();
                b.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, null, new RasterizerState
                {
                    ScissorTestEnable = true
                });
                Game1.graphics.GraphicsDevice.ScissorRectangle = scissor_rect;
                Utility.drawTextWithShadow(b, description, Game1.dialogueFont, new Vector2(xPositionOnScreen + 64, (float)yPositionOnScreen - scrollAmount + 96f), Game1.textColor);
                float yPos = (float)(yPositionOnScreen + 96) + description_size.Y + 32f - scrollAmount;

                for (int j = 0; j < _objectiveText.Count; j++)
                {
                    string parsed_text = Game1.parseText(_objectiveText[j], width: base.width - 192, whichFont: Game1.dialogueFont);
                    Utility.drawWithShadow(b, Game1.mouseCursors, new Vector2((float)(xPositionOnScreen + 96) + 8f * Game1.dialogueButtonScale / 10f, yPos), new Rectangle(412, 495, 5, 4), Color.White, (float)Math.PI / 2f, Vector2.Zero);
                    Color text_color = Color.DarkBlue;
                    Utility.drawTextWithShadow(b, parsed_text, Game1.dialogueFont, new Vector2(xPositionOnScreen + 128, yPos - 8f), text_color);
                    yPos += Game1.dialogueFont.MeasureString(parsed_text).Y;

                    _contentHeight = yPos + scrollAmount - (float)scissor_rect.Y;
                }
                b.End();
                b.GraphicsDevice.ScissorRectangle = cached_scissor_rect;
                b.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, null, null);

                if (NeedsScroll())
                {
                    if (scrollAmount > 0f)
                    {
                        b.Draw(Game1.staminaRect, new Rectangle(scissor_rect.X, scissor_rect.Top, scissor_rect.Width, 4), Color.Black * 0.15f);
                    }
                    if (scrollAmount < _contentHeight - _scissorRectHeight)
                    {
                        b.Draw(Game1.staminaRect, new Rectangle(scissor_rect.X, scissor_rect.Bottom - 4, scissor_rect.Width, 4), Color.Black * 0.15f);
                    }
                }
            }
            if (NeedsScroll())
            {
                upArrow.draw(b);
                downArrow.draw(b);
                scrollBar.draw(b);
            }
            if (currentPage < pages.Count - 1 && transactionPage == -1)
            {
                forwardButton.draw(b);
            }
            if (currentPage > 0 || transactionPage != -1)
            {
                backButton.draw(b);
            }
            base.draw(b);
            Game1.mouseCursorTransparency = 1f;
            drawMouse(b);
            if (hoverText.Length > 0)
            {
                IClickableMenu.drawHoverText(b, hoverText, Game1.dialogueFont);
            }
        }
    }
}
